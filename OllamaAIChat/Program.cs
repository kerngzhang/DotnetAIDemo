
using Microsoft.Extensions.AI;
using OllamaSharp;

//创建一个终结点
Uri endpoint = new("http://localhost:11434");

//创建客户端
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



