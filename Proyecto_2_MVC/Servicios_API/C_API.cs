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


    //-------------------------------------------------------------------------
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
    public async Task<List<Usuario_M>?> Consultar_U()
    {
        var respuesta = await _httpClient.GetAsync("api/Usuario");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<List<Usuario_M>>();


    }

    public async Task<Usuario_M?> Consultar_U_ID(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Usuario/{id}");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Usuario_M>();


    }

    public async Task<bool> Crear_U(Registro_M registro_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Usuario", registro_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Actu_U(int id, Usuario_M usuario_M)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Usuario/{id}", usuario_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Eliminar_U(int id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Usuario/{id}");

        return respuesta.IsSuccessStatusCode;

    }
    //----------------------------------------------------------------------------------
    //CRUD PARA TAREAS
    public async Task<List<Tarea_M>?> Consultar_T()
    {
        var respuesta = await _httpClient.GetAsync("api/Tareas");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<List<Tarea_M>>();


    }

    public async Task<Tarea_M?> Consultar_T_ID(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Tareas/{id}");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Tarea_M>();


    }

    public async Task<bool> Crear_T(Tarea_M tarea_M)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Tareas", tarea_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Actu_T(int id, Tarea_M tarea_M)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Tareas/{id}", tarea_M);

        return respuesta.IsSuccessStatusCode;

    }

    public async Task<bool> Eliminar_T(int id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Tareas/{id}");

        return respuesta.IsSuccessStatusCode;

    }
    //----------------------------------------------------------------------------------------+
    //CONSULTAS DASH
    public async Task<Dash_M?> Consultar_D()
    {
        var respuesta = await _httpClient.GetAsync("api/Dash");
        if (!respuesta.IsSuccessStatusCode)
        {

            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<Dash_M>();


    }
    //----------------------------------------------------------------------------------------
    //MOSTRAR ESTADOS Y PRIORIDADES
    public async Task<List<Catalogo_M>?> Consultar_Estados()
    {
        return await _httpClient.GetFromJsonAsync<List<Catalogo_M>>(
            "api/Catalogo/Estados");
    }

    public async Task<List<Catalogo_M>?> Consultar_Prioridades()
    {
        return await _httpClient.GetFromJsonAsync<List<Catalogo_M>>(
            "api/Catalogo/Prioridades");
    }

    public async Task<List<Catalogo_M>?> Consultar_Roles()
    {
        return await _httpClient.GetFromJsonAsync<List<Catalogo_M>>(
            "api/Catalogo/Roles");
    }


    public async Task<List<Usuario_M>?> Consultar_P(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/U?id={id}");

        if (!respuesta.IsSuccessStatusCode)
        {
            return null;
        }

        return await respuesta.Content.ReadFromJsonAsync<List<Usuario_M>>();
    }



}
