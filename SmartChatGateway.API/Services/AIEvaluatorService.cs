using OpenAI.Chat;
using SmartChatGateway.API.Models;

namespace SmartChatGateway.API.Services;

public class AIEvaluatorService
{
    private readonly string _apiKey;

    public AIEvaluatorService(
        IConfiguration configuration)
    {
        _apiKey = configuration["OpenAI:ApiKey"];
    }

    public async Task<EvaluationResult> EvaluateAsync(
        string question,
        string context,
        string answer)
    {
        var client = new ChatClient(
            model: "gpt-4.1-mini",
            apiKey: _apiKey);

        var evaluationPrompt = $@"
You are an AI evaluator.

Evaluate the answer based ONLY on the provided context.

QUESTION:
{question}

CONTEXT:
{context}

ANSWER:
{answer}

Return:

1. Is the answer grounded in context?
2. Is the answer relevant?
3. Score from 1-10
4. Short reasoning

Format:
Grounded: true/false
Relevant: true/false
Score: number
Reason: text
";

        var result =
            await client.CompleteChatAsync(
                evaluationPrompt);

        var text =
            result.Value.Content[0].Text;

        //-----------------------------------
        // VERY SIMPLE PARSING
        //-----------------------------------

        return new EvaluationResult
        {
            IsGrounded =
                text.Contains("Grounded: true"),

            IsRelevant =
                text.Contains("Relevant: true"),

            Score = ExtractScore(text),

            Reasoning = text
        };
    }

    private double ExtractScore(string text)
    {
        var match =
            System.Text.RegularExpressions.Regex.Match(
                text,
                @"Score:\s*(\d+)");

        if (match.Success)
        {
            return double.Parse(match.Groups[1].Value);
        }

        return 0;
    }
}