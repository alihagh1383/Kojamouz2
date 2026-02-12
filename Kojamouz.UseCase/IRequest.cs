
namespace Kojamouz.UseCase
{
    public interface IRequest;
    public interface IRequestHandler<T> where T : IRequest
    {
        public Task Request(T request, CancellationToken ctx = default);
    };
    public interface IRequest<TR>;
    public interface IRequestHandler<T, TR> where T : IRequest<TR>
    {
        public Task<TR> Request(T request, CancellationToken ctx = default);
    };
}
