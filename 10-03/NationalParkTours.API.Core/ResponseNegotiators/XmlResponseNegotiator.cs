using System.Net.Mime;
using System.Runtime.Serialization;
using Carter;
using Microsoft.Net.Http.Headers;

public class XMLResponseNegotiator : IResponseNegotiator
{
    public bool CanHandle(MediaTypeHeaderValue accept)
    {
        return accept.MatchesMediaType(MediaTypeNames.Application.Xml);
    }

    public async Task Handle<T>(HttpRequest req, HttpResponse res, T model, CancellationToken ct)
    {
        res.ContentType = MediaTypeNames.Application.Xml;
        var serializer = new DataContractSerializer(typeof(T));

        using (var ms = new MemoryStream())
        {
            serializer.WriteObject(ms, model);
            ms.Position = 0;
            await ms.CopyToAsync(res.Body, ct);
        }
    }
}
