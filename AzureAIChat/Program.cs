using Azure;
using Azure.AI.Inference;
using System.Linq;

Uri endpoint = new("https://models.github.ai/inference");
AzureKeyCredential azureKeyCredential = new AzureKeyCredential("git-token");
ChatCompletionsClient chatClient = new ChatCompletionsClient(endpoint, azureKeyCredential);
ChatCompletionsOptions chatCompletionsOptions = new ChatCompletionsOptions()
{
    Model = "deepseek/DeepSeek-V3-0324",
    Temperature = 0.8f,
    MaxTokens = 2048
};

while (true)
{
    Console.Write("请输入你的问题:");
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

