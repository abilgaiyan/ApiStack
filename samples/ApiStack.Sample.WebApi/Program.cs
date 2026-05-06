using ApiStack.Core.Extensions;
using ApiStack.Providers.OpenAI;
using ApiStack.Providers.Gemini;
using ApiStack.Providers.Groq;
using ApiStack.Providers.AmazonSP;
var builder = WebApplication.CreateBuilder(args);

// Bind OpenAI options
builder.Services.Configure<OpenAiOptions>(builder.Configuration.GetSection("OpenAI"));

// Register OpenAI provider with resilience pipeline
builder.Services.AddApiProvider<OpenAiService>(
    client =>
    {
        var options = builder.Configuration.GetSection("OpenAI").Get<OpenAiOptions>();
        if (options == null) throw new InvalidOperationException("OpenAI options not configured");
        if (string.IsNullOrEmpty(options.BaseUrl)) throw new InvalidOperationException("OpenAI BaseUrl not configured");
        client.BaseAddress = new Uri(options.BaseUrl);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.ApiKey}");
    },
    pipelineName: "openai-pipeline"
);

// Bind Gemini options
builder.Services.Configure<GeminiOptions>(builder.Configuration.GetSection("Gemini"));

// Register Gemini provider with resilience pipeline
builder.Services.AddApiProvider<GeminiService>(
    client =>
    {
       
        var options = builder.Configuration.GetSection("Gemini").Get<GeminiOptions>();
        if (options == null) throw new InvalidOperationException("Gemini options not configured");
        if (string.IsNullOrEmpty(options.BaseUrl)) throw new InvalidOperationException("Gemini BaseUrl not configured");
        client.BaseAddress = new Uri(options.BaseUrl);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.ApiKey}");
    },
    pipelineName: "gemini-pipeline"
);

// Bind Groq options
builder.Services.Configure<GroqOptions>(builder.Configuration.GetSection("Groq"));

// Register Groq provider with resilience pipeline
builder.Services.AddApiProvider<GroqService>(
    client =>
    {
        var options = builder.Configuration.GetSection("Groq").Get<GroqOptions>();
        if (options == null) throw new InvalidOperationException("Groq options not configured");
        if (string.IsNullOrEmpty(options.BaseUrl)) throw new InvalidOperationException("Groq BaseUrl not configured");
        client.BaseAddress = new Uri(options.BaseUrl);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.ApiKey}");
    },
    pipelineName: "groq-pipeline"
);

// Bind AmazonSP options
builder.Services.Configure<AmazonSpOptions>(builder.Configuration.GetSection("AmazonSP"));

// Register AmazonSP provider with resilience pipeline
builder.Services.AddApiProvider<AmazonSpService>(
    client =>
    {
        var options = builder.Configuration.GetSection("AmazonSP").Get<AmazonSpOptions>();
        if (options == null) throw new InvalidOperationException("AmazonSP options not configured");
        if (string.IsNullOrEmpty(options.BaseUrl)) throw new InvalidOperationException("AmazonSP BaseUrl not configured");
        if (string.IsNullOrEmpty(options.RefreshToken)) throw new InvalidOperationException("AmazonSP RefreshToken not configured");

        client.BaseAddress = new Uri(options.BaseUrl);

        // Amazon SP-API requires OAuth2 authorization headers
        client.DefaultRequestHeaders.Add("x-amz-access-token", options.RefreshToken);
    },
    pipelineName: "amazonsp-pipeline"
);


var app = builder.Build();
app.MapGet("/", () => "ApiStack WebAPI running...");
app.Run();
