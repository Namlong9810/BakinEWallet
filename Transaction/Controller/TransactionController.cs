using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/transaction")]
public class TransactionController
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }
    // Tạo mới transaction
    [HttpPost("")]
    public async Task<ApiResponse<Object>> InitTransaction(TransactionRequest request)
    {
        TransactionResponse result = await _transactionService.InitTransaction(request);
        return ApiResponse<Object>.Success(result);
    }

    // Xem Thông tin giao dịch
    [HttpGetAttribute("{TransactionID}")]
    public async Task<ApiResponse<Object>> GetTransactionInfo(string TransactionID)
    {
        //TODO Lấy thông tin giao dịch từ database và trả về cho client
        return ApiResponse<Object>.Success(null);
    }

    // Lấy danh sách giao dịch
    [HttpGetAttribute("list")]
    public  async Task<ApiResponse<Object>> GetTransactionList()
    {
        //TODO Lấy danh sách giao dịch từ database và trả về cho client
        return ApiResponse<Object>.Success(null);
    }
}