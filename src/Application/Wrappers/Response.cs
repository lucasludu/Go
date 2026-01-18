using Application.Constants;

namespace Application.Wrappers
{
    public class Response<T>
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public T Data { get; set; }

        public Response()
        {

        }

        public Response(T data, string message = null)
        {
            this.Succeeded = true;
            this.Message = message;
            this.Data = data;
        }

        public Response(string message)
        {
            this.Succeeded = false;
            this.Message = message;
        }

        public static Response<T> SuccessResponse(T data)
        {
            return new Response<T>(data, ApiMessages.Success());
        }

        public static Response<T> CreatedSuccessResponse(T data)
        {
            return new Response<T>(data, ApiMessages.Success());
        }

        public static Response<T> UpdatedSuccessResponse(T data)
        {
            return new Response<T>(data, ApiMessages.UpdatedSuccess());
        }

        public static Response<T> SuccessResponse(T data, string message)
        {
            return new Response<T>(data, message);
        }

        public static Response<T> DeleteSuccessResponse(T data)
        {
            return new Response<T>(data, ApiMessages.DeleteSuccess());
        }

        public static Response<T> FailResponse(string message)
        {
            return new Response<T> { Message = message, Succeeded = false };
        }

        public static Response<T> FailResponseMessage(T data)
        {
            return new Response<T>(data, ApiMessages.NotFoundMessage());
        }
    }
}
