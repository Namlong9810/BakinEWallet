using System.Net;

public class ApiResponse<T>
{
    public String Code {get; set;}
    public String Message {get; set;} = null!;

    public T Data {get; set;}

    public ApiResponse(String code, string message, T data)
    {
        Code = code;
        Message = message;
        Data = data;
    }


    public static ApiResponse<T> Success(T data)
    {
        return new ApiResponse<T>(HttpStatusCode.OK.ToString(), "Success", data);
    }

    public static ApiResponse<T> Failed(String code, T data, String message)
    {
        return new ApiResponse<T>(code, message, data);
    }
}