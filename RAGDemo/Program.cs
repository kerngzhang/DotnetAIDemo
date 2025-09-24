using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using RAGDemo;
using System.Reflection.Emit;

//必须有一个向量存储
var vectorStore = new InMemoryVectorStore();

//从向量库中获取数据集合
var movies = vectorStore.GetCollection<int, Movie>("Movies");

//如果向量集合不存在，创建
await movies.EnsureCollectionExistsAsync();

//创建嵌入式生成器
IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new EmbeddingsClient(
    new Uri("https://models.github.ai/inference"),
    new Azure.AzureKeyCredential("git-token"))
    .AsIEmbeddingGenerator("openai/text-embedding-3-small");

//添加到向量存储
var allMovies = GetMoveData();
foreach (var movie in allMovies)
{
    //生成向量值
    movie.Vector = await embeddingGenerator.GenerateVectorAsync(movie.Description);
    //添加到存储库
    await movies.UpsertAsync(movie);
}

//创建用于检索的文本
string query = "推荐一部讲蛇的电影";
ReadOnlyMemory<float> queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);

//创建检索选项
//VectorSearchOptions<Movie> searchOptions = new VectorSearchOptions<Movie>
//{
//    VectorProperty = c => c.Vector
//};

IAsyncEnumerable<VectorSearchResult<Movie>> results =
    movies.SearchAsync(queryEmbedding, top: 1/*,options:searchOptions*/);

await foreach (VectorSearchResult<Movie> result in results)
{
    Console.WriteLine($"Name: {result.Record.Title}");
    Console.WriteLine($"Description: {result.Record.Description}");
    Console.WriteLine($"Vector match score: {result.Score}");
}

static List<Movie> GetMoveData()
{
    var result = new List<Movie>();
    result.Add(new Movie
    {
        Key = 1,
        Title = "再见阿龙",
        Description = "阿龙（郑中基 饰）与八岁女儿萤萤（傅舜盈 饰）相依为命，因背负着前妻的赌债而生活潦倒，但积极乐观的他从没有抱怨半句，深信好人有好报。苦尽甘来，阿龙终于还清债务，并决定带女儿去泰国旅游，只可惜萤萤在旅程中被拐子集团掳走了。痛失至亲的阿龙彻底放弃以往信念，为了留下竟不惜与泰国华侨阿兰（周秀娜 饰）再婚。两年来他一直暗中打听拐子集团的消息，不惜牺牲一切的阿龙，化身成双手沾血的复仇者。最后他能够重拾昔日的善念，大彻大悟，还是坠入万劫不复的仇恨地狱呢？"
    });
    result.Add(new Movie
    {
        Key = 2,
        Title = "工厂蛇患",
        Description = "东南亚某工厂在一次意外中挖出了被群蛇占据的墓穴，工厂惨遭蛇患，无数工人命丧蛇口。幸存者们组织捕蛇小队清理蛇患，却陷入更大危机。"
    });
    result.Add(new Movie
    {
        Key = 3,
        Title = "功夫梦：融合之道",
        Description = "功夫少年李峰（王班 饰）初入纽约，因帮朋友解围反遭当地空手道冠军“美式霸凌”，便决心参加空手道大赛赢回尊重。昔日恩师韩师傅（成龙 饰）远渡重洋携空手道大师丹尼尔（拉尔夫·马基奥 饰）出手相助，将纽约化成训练场对李峰开启宗师特训。在师傅们的教导下，李峰能否将两个武术流派融会贯通，用胜利赢得尊重并开辟属于自己的武学之道"
    });
    result.Add(new Movie
    {
        Key = 4,
        Title = "哪吒之魔童闹海",
        Description = "天劫之后，哪吒、敖丙的灵魂虽保住了，但肉身很快会魂飞魄散。太乙真人打算用七色宝莲给二人重塑肉身。但是在重塑肉身的过程中却遇到重重困难，哪吒、敖丙的命运将走向何方？"
    });
    return result;
}