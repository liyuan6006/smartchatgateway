namespace SmartChatGateway.API.Models;

public class EvaluationResult
{
    public bool IsGrounded { get; set; }

    public bool IsRelevant { get; set; }

    public double Score { get; set; }

    public string Reasoning { get; set; }
}