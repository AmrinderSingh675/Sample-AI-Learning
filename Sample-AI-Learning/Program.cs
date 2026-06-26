//using Microsoft.EntityFrameworkCore;
//using Microsoft.SemanticKernel;
//using Npgsql;
//using Sample_AI_Learning;
//using Sample_AI_Learning.CommonService;
//using Sample_AI_Learning.Plugins;
//using Sample_AI_Learning.RAGService;

//var builder = WebApplication.CreateBuilder(args);

////NpgsqlConnection.GlobalTypeMapper.UseVector();

//builder.Services.AddControllersWithViews();

//builder.Services.AddTransient<Kernel>(sp =>
//{
//    var kernelBuilder = Kernel.CreateBuilder();
//    // Connects to your local running Ollama instance
//    kernelBuilder.AddOllamaChatCompletion(
//        modelId: "phi3:mini",
//        endpoint: new Uri("http://localhost:11434")
//    );
//    return kernelBuilder.Build();
//});

//builder.Services.ConfigureVectorDatabase(builder.Configuration);

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
//        o => o.UseVector()));

//builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>();
//builder.Services.AddHttpClient<ILLMService, LLMService>();
//builder.Services.AddScoped<IDocumentService, DocumentService>();
//builder.Services.AddScoped<ITextChunkerService, TextChunkerService>();
//builder.Services.AddScoped<IRagService, RagService>();
//builder.Services.AddScoped<IVectorSearchService, VectorSearchService>();
//builder.Services.AddScoped<IQueryRewriterService, QueryRewriterService>();
//builder.Services.AddScoped<IWebSearchService, WebSearchService>();


//var app = builder.Build();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();





using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Npgsql;
using Sample_AI_Learning;
using Sample_AI_Learning.CommonService;
using Sample_AI_Learning.Plugins;
using Sample_AI_Learning.RAGService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. Vector Database Configuration & EF Context
builder.Services.ConfigureVectorDatabase(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseVector()));

// 2. Register HTTP Clients & Core Business Infrastructure
builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>();
builder.Services.AddHttpClient<ILLMService, LLMService>();
builder.Services.AddHttpClient<IQueryRewriterService, QueryRewriterService>();
builder.Services.AddHttpClient<IWebSearchService, WebSearchService>();

builder.Services.AddScoped<IVectorSearchService, VectorSearchService>();
builder.Services.AddScoped<ITextChunkerService, TextChunkerService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IRagService, RagService>();

builder.Services.AddScoped<Kernel>(sp =>
{
    var builder = Kernel.CreateBuilder();

    builder.AddOllamaChatCompletion(
        modelId: "llama3.1:8b",
        endpoint: new Uri("http://localhost:11434"));

    var kernel = builder.Build();

    kernel.Plugins.AddFromType<VectorSearchPlugin>(
        "InternalDocsPlugin",
        serviceProvider: sp);

    kernel.Plugins.AddFromType<WebSearchPlugin>(
        "WebSearchPlugin",
        serviceProvider: sp);

    return kernel;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();