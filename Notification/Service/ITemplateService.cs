public interface ITemplateService
{
    string GenerateContent(string template, Dictionary<string, object> data);
}