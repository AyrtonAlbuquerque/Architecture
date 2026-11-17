namespace Application.Abstractions
{
    public interface IJob
    {
        Task RunAsync();
    }
}