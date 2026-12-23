namespace SmartSort.Classes;

public class TransferRequest
{
    public string origin { get; private set; }
    private int numRetries = 0;
    
    public TransferRequest(string origin, int numRetries = 0)
    {
        this.origin = origin;
        this.numRetries = numRetries;
    }
}