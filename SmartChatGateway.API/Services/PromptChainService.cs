using OpenAI.Chat;

namespace SmartChatGateway.API.Services;

public class PromptChainService
{
    private readonly string _apiKey;
    private readonly ILogger<PromptChainService> _logger;
    private readonly AIEvaluatorService _evaluator;
    public PromptChainService(
        IConfiguration configuration, ILogger<PromptChainService> logger, AIEvaluatorService evaluator  )
    {
        _apiKey = configuration["OpenAI:ApiKey"];
        _logger = logger;
        _evaluator = evaluator;
    }

    public async Task<string> ProcessAsync(
        string userQuestion)
    {
        var client = new ChatClient(
            model: "gpt-4.1-mini",
            apiKey: _apiKey);

        //-----------------------------------
        // STEP 1 — Detect Intent
        //-----------------------------------

        var intentMessages =
            new List<ChatMessage>
            {
                new SystemChatMessage(
                    @"Classify the user's intent.

Possible intents:
- Banking
- Fraud
- CreditCard
- General"),

                new UserChatMessage(userQuestion)
            };

        var intentResult =
            await client.CompleteChatAsync(
                intentMessages);

        var intent =
            intentResult.Value.Content[0].Text;

        //-----------------------------------
        // STEP 2 — Retrieve Context
        //-----------------------------------

        string context =
            GetContext(intent);

        //-----------------------------------
        // STEP 3 — Final AI Response
        //-----------------------------------

        var finalMessages =
            new List<ChatMessage>
            {
                new SystemChatMessage($@"
You are a banking AI assistant.

RULES:
- Only answer using provided context
- If answer not found say:
'I don't know'

CONTEXT:
{context}
"),

                new UserChatMessage(userQuestion)
            };

        var finalResult =
            await client.CompleteChatAsync(
                finalMessages);

        var finalAnswer =
            finalResult.Value.Content[0].Text;

        //-----------------------------------
        // STEP 4 — Evaluation
        //-----------------------------------

        var evaluation =
         await _evaluator.EvaluateAsync(
             userQuestion,
             context,
             finalAnswer);

        _logger.LogInformation(
            "Grounded: {Grounded}",
            evaluation.IsGrounded);

        _logger.LogInformation(
            "Relevant: {Relevant}",
            evaluation.IsRelevant);

        _logger.LogInformation(
            "Score: {Score}",
            evaluation.Score);

        _logger.LogInformation(
            "Reasoning: {Reasoning}",
            evaluation.Reasoning);
        return finalAnswer;
    }

    private string GetContext(string intent)
    {
        if (intent.Contains("Fraud"))
        {
            return @"
Fraud Policy:
- Freeze card immediately
- Call fraud department
- Review transactions";
        }

        if (intent.Contains("CreditCard"))
        {
            return @"
Credit Card Policy:
- APR is 19%
- Late fee is $35";
        }

        return @"
General Banking Information:
- Bank hours are 9AM to 5PM";
    }

    private void EvaluateAnswer(
        string question,
        string answer,
        string context)
    {



        _logger.LogInformation(
            "Answer: {Answer}",
            answer);

        _logger.LogInformation(
            "Context: {Context}",
            context);

        //-----------------------------------
        // Simple Evaluation Example
        //-----------------------------------

        bool grounded =
            context.Contains("Freeze") &&
            answer.Contains("Freeze");

        _logger.LogInformation(
            "Grounded: {Grounded}",
            grounded);

        _logger.LogInformation("=====================");
    }
}