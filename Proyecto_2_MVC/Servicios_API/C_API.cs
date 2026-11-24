using Proyecto_2_MVC.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Proyecto_2_MVC.Servicios_API;

public class C_API
{
    private readonly HttpClient _httpClient;
    private readonly Config_API _config;

    public C_API(HttpClient httpClient, Microsoft.Extensions.Options.IOptions<Config_API> options)
    {
        _httpClient = httpClient;
        _config = options.Value;
        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
    }

    public void Agregar_T(string Token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);

    }

    public async Task<Respuesta?> Inicio_sesion(Inicio_Sesion_M sesion_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Inicio", sesion_M);
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Respuesta>();
    }


    public async Task<Respuesta?> Registro(Registro_M registro_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Registro_U", registro_M);
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Respuesta>();
    }
}
