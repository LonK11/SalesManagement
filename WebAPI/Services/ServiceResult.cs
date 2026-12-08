namespace WebAPI.Services
{
    public enum ServiceStatus
    {
        Success,
        NotFound,  
        Conflict,   
        Invalid     
    }

    public class ServiceResult
    {
        public ServiceStatus Status { get; init; }
        public string? Error { get; init; }
        public bool IsSuccess => Status == ServiceStatus.Success;

        public static ServiceResult Ok() => new() { Status = ServiceStatus.Success };
        public static ServiceResult Fail(ServiceStatus status, string error) =>
            new() { Status = status, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; init; }

        public static ServiceResult<T> Ok(T data) =>
            new() { Status = ServiceStatus.Success, Data = data };

        public new static ServiceResult<T> Fail(ServiceStatus status, string error) =>
            new() { Status = status, Error = error };
    }
}