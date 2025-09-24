

### 获取github token
- [登陆github]("https://github.com")
- 点击个人图像
- Settings
- Developer Settings
- Personal access tokens : Tokens (classic)
- 点击`Generate new token` : `Generate new token (classic)`
- 在Note中输入秘钥名称
- 选择过期时间`Expiration`
- 点击`Generate token`
- 保存密钥
- 
### Microsoft免费的AI测试平台
[AI测试平台]("https://github/marketplace")
- 左侧`Models` -> `Catalog`  预览大模型
- 选择模型
- 右侧`Use this model`
- 查看model介绍


### Azure AI Chat
安装Nuget包
- Azure.AI.OpenAI
- Azure.AI.Inference
- 创建API结点
```C sharp
Uri endpoint = new("https://models.inference.ai.azure.com")
```
- 创建一个Azure的证书,Token一般放在配置文件或环境变量
```c sharp
AzureKeyCredential azureKeyCredential = new AzureKeyCredential("github-token");
```
- 创建对话客户端对象
```c sharp
ChatCompletionsClient chatClient = new ChatCompletionsClient(entpoint,azureKeyCredential);
```
- 创建客户端配置
```c sharp
ChatCompletionOptions chatCompletionsOptions = new ChatCompletionsOptions()
{
	Model = "DeepSeek-V3",
	Temperature = 0.8f,//越低越精准
	MaxTokens=2048
};
```
- 添加对话
```c sharp
Console.Write("请输入你的问题");
string msg = Console.ReadLine();
chatCompletionsOptions.Messages.Add(
	new ChatRequestUserMessage(msg)
);
```
- 发送对话请求
 ```c sharp
var result = await chatClient.CompleteAsync(chatCompletionsOptions);
Console.WriteLine(result.Value.Content);
```

- 连续对话
```c sharp
while(true)
{
	Console.Write("请输入你的问题");
	string msg = Console.ReadLine();
	chatCompletionsOptions.Messages.Add(
		new ChatRequestUserMessage(msg)
	);

	var result = await chatClient.CompleteAsync(chatCompletionsOptions);

	//添加AI信息到消息上下文
	chatCompletionsOptions.Messages.Add(
		new ChatRequestAssistantMessage(result.Value.Content)
	);

	Console.WriteLine(result.Value.Content);
}
```

### Ollama Chat
安装Nuget包
- Microsoft.Extensions.AI
- OllamaSharp

```C sharp
using Microsoft.Extensions.AI;
using OllamaSharp;

//创建一个终结点
Uri endpoint = new("http://localhost:11434");

//创建客户端,使用IChatClient
IChatClient chatClient = new OllamaApiClient(endpoint, "qwen3:4b");

//保存历史消息
List<ChatMessage> messages = new List<ChatMessage>();
while (true)
{
    //用户信息输入
    Console.WriteLine("请输入问题: ");
    string msg = Console.ReadLine();

    //发送消息到模型
    ChatMessage message = new ChatMessage(ChatRole.User, msg);
    messages.Add(message);
    
    var result = await chatClient.GetResponseAsync(messages);
    chatClient.GetStreamingResponseAsync(messages);
    messages.Add(new ChatMessage(ChatRole.Assistant,result.Text));
    //输出消息
    Console.WriteLine(result.Text);
}
```

### 抽象层AI
安装Nuget包
- Azure.AI.OpenAI
- Microsoft.Extensions.AI
- Microsoft.Extensions.AI.AzureAIInference
- OllamaSharp

```c sharp
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using OllamaSharp;

//创建API终结点
Uri endpoint = new("https://models.github.ai/inference");

//创建凭据
AzureKeyCredential azureKeyCredential = new AzureKeyCredential("git-token");

//聊天对像(抽象)
IChatClient chatClient = new ChatCompletionsClient(endpoint, azureKeyCredential).AsIChatClient("deepseek/DeepSeek-V3-0324");
//OLLAMA
//IChatClient ollamaClient = new OllamaApiClient("http://localhost:11434", "qwen3:4b");

//消息
List<ChatMessage> messages = new List<ChatMessage>();
while (true)
{
    Console.WriteLine("请输入问题： ");
    string msg = Console.ReadLine();

    ChatMessage message = new ChatMessage(Microsoft.Extensions.AI.ChatRole.User, msg);
    messages.Add(message);

    var result = await chatClient.GetResponseAsync(messages);
    messages.Add(new ChatMessage(Microsoft.Extensions.AI.ChatRole.Assistant, result.Text));
    Console.WriteLine($"AI: {result.Text}");
}
```


### 流式输出
```C#
//流式输出
while (true)
{
    Console.WriteLine("请输入问题： ");
    string msg = Console.ReadLine();

    ChatMessage message = new ChatMessage(Microsoft.Extensions.AI.ChatRole.User, msg);
    messages.Add(message);

    var result = chatClient.GetStreamingResponseAsync(messages);
    var sb = new StringBuilder();
    Console.WriteLine($"AI: ");
    await foreach (var item in result)
    {
        sb.Append(item.Text);
        Console.Write(item.Text);
    }
    messages.Add(new ChatMessage(Microsoft.Extensions.AI.ChatRole.Assistant, sb.ToString()));
    //messages.AddMessages(new List<ChatResponseUpdate>());
}
```

### 调用自定义方法
定义工具方法
```c sharp
[Description("获取天气信息")]
static string GetWeather()
{
    return "今天天晴";
}

```
设置Chat配置选项
```c sharp
//创建Chat配置选项
ChatOptions chatOptions = new ChatOptions
{
    Tools = [
        AIFunctionFactory.Create(GetWeather)
        ]
};

```

配置聊天支持
```c sharp
IChatClient chatClient = new ChatCompletionsClient(endpoint, azureKeyCredential)
    .AsIChatClient("openai/gpt-4o")
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

    ... ...
    var result = chatClient.GetStreamingResponseAsync(messages,chatOptions);

```

### 向量存储RAG检索
安装Nuget包
- Microsoft.Extensions.AI
- Microsoft.Extensions.AI.AzureAIInference或OllamaSharp或其它
- Microsoft.Extensions.VectorData.Abstractions
- Microsoft.SemanticKernel.Connectors.InMemory
创建实体类
```c sharp
    public class Movie
    {
        [VectorStoreKey]
        public int Key { get; set; }
        [VectorStoreData]
        public string Title { get; set; }=string.Empty;
        [VectorStoreData]
        public string Description { get; set; }=string.Empty;
        [VectorStoreVector(384)]
        public ReadOnlyMemory<float> Vector { get; set; }
    }
```
初始值
```c sharp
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
```

实现
```c sharp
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
```



