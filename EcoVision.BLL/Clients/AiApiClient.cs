using System.Net.Http.Headers;
namespace EcoVision.BLL.Clients;
public sealed class AiApiClient(HttpClient httpClient):Interfaces.IAiApiClient { public async Task<string> AnalyzeAsync(Stream media,string contentType,CancellationToken ct=default){ using var content=new StreamContent(media); content.Headers.ContentType=MediaTypeHeaderValue.Parse(contentType); using var response=await httpClient.PostAsync("/analyze",content,ct); response.EnsureSuccessStatusCode(); return await response.Content.ReadAsStringAsync(ct); } }
