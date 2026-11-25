using Microsoft.AspNetCore.Components.Web;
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

    //CRUD PARA PROYECTOS
    public async Task<List<Proyecto_M>?> Consultar_P()
    {
        var respuesta = await _httpClient.GetAsync("api/Proyectos");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync <List<Proyecto_M>>();


    }

    public async Task<Proyecto_M?> Consultar_P_ID(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Proyectos/{id}");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Proyecto_M>();


    }

    public async Task<bool> Crear_P(Proyecto_M proyecto_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Proyectos", proyecto_M);
        
        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Actu_P(int id, Proyecto_M proyecto_M)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Proyectos/{id}", proyecto_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Eliminar_P(int id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Proyectos/{id}");

        return respuesta.IsSuccessStatusCode;

    }
    //------------------------------------------------------------------------------------------------------
    //CRUD PARA USUARIOS
    public async Task<List<Proyecto_M>?> Consultar_T()
    {
        var respuesta = await _httpClient.GetAsync("api/Proyectos");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<List<Proyecto_M>>();


    }

    public async Task<Proyecto_M?> Consultar_T_ID(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Proyectos/{id}");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Proyecto_M>();


    }

    public async Task<bool> Crear_T(Proyecto_M proyecto_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Proyectos", proyecto_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Actu_T(int id, Proyecto_M proyecto_M)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Proyectos/{id}", proyecto_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Eliminar_T(int id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Proyectos/{id}");

        return respuesta.IsSuccessStatusCode;

    }

    //CRUD PARA TAREAS




}
