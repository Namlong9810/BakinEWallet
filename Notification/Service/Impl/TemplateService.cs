public class TemplateService : ITemplateService
{
    public string GenerateContent(string template, Dictionary<string, object> data)
    {
        foreach (var key in data.Keys)
        {
            template = template.Replace($"{{{{{key}}}}}", data[key].ToString());
        }
        return template;
    }
}