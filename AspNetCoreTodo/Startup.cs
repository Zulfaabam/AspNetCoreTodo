public class Startup
{
  public IConfiguration Configuration { get; }
  
  public Startup(IConfiguration configuration)
  {
    Configuration = configuration;
  }

  public void ConfigureServices(IServiceCollection services)
  {
    services.AddSingleton<ITodoItemService, FakeTodoItemService>();

    services.AddMvc();
  }
}