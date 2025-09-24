

using Azure;
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel;
using System.Text;

//创建API终结点
Uri endpoint = new("https://models.github.ai/inference");

//创建凭据
AzureKeyCredential azureKeyCredential = new AzureKeyCredential("git-token");

//创建Chat配置选项
ChatOptions chatOptions = new ChatOptions
{
    Tools = [
        AIFunctionFactory.Create(GetWeather)
        ]
};

//聊天对像(抽象)
IChatClient chatClient = new ChatCompletionsClient(endpoint, azureKeyCredential).AsIChatClient("openai/gpt-4o")
    .AsBuilder().UseFunctionInvocation().Build();
//OLLAMA
//IChatClient ollamaClient = new OllamaApiClient("http://localhost:11434", "qwen3:4b");

//消息
List<ChatMessage> messages = new List<ChatMessage>();
//while (true)
//{
//    Console.WriteLine("请输入问题： ");
//    string msg = Console.ReadLine();

//    ChatMessage message = new ChatMessage(Microsoft.Extensions.AI.ChatRole.User, msg);
//    messages.Add(message);

//    var result = await chatClient.GetResponseAsync(messages);
//    messages.Add(new ChatMessage(Microsoft.Extensions.AI.ChatRole.Assistant, result.Text));
//    Console.WriteLine($"AI: {result.Text}");
//}

//流式输出
while (true)
{
    Console.WriteLine();
    Console.WriteLine("请输入问题： ");
    string msg = Console.ReadLine();

    ChatMessage message = new ChatMessage(Microsoft.Extensions.AI.ChatRole.User, msg);
    messages.Add(message);

    var result = chatClient.GetStreamingResponseAsync(messages,chatOptions);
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

//定义工具方法
[Description("获取天气信息")]
static string GetWeather()
{
    return "今天天晴";
}
