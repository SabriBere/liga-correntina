using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task CA1_cargar_un_resultado_valido_responde_201_con_id_nuevo()
    {
        var nuevo = new { fecha = 4, local = "river", visitante = "alvear", golesLocal = 2, golesVisitante = 0 };

        var respuesta = await factory.CreateClient().PostAsJsonAsync("/partidos", nuevo);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var partido = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.True(partido!.Id > 12);
        Assert.Equal(2, partido.GolesLocal);
    }

    [Fact]
    public async Task CA2_cargar_un_equipo_inexistente_responde_400()
    {
        var nuevo = new { fecha = 4, local = "nada", visitante = "alvear", golesLocal = 1, golesVisitante = 0 };

        var respuesta = await factory.CreateClient().PostAsJsonAsync("/partidos", nuevo);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA2_cargar_goles_negativos_responde_400()
    {
        var nuevo = new { fecha = 4, local = "river", visitante = "alvear", golesLocal = -1, golesVisitante = 0 };

        var respuesta = await factory.CreateClient().PostAsJsonAsync("/partidos", nuevo);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA3_devuelve_los_partidos_del_equipo_ordenados_por_fecha()
    {
        var partidos = await factory.CreateClient().GetFromJsonAsync<Partido[]>("/equipos/camba-cua/partidos");

        Assert.Equal([1, 6, 9], partidos!.Select(p => p.Id).ToArray());
    }

    [Fact]
    public async Task CA4_equipo_inexistente_responde_404()
    {
        var respuesta = await factory.CreateClient().GetAsync("/equipos/nada/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task E2E_HU1_HU2_cargar_un_resultado_y_verlo_al_consultar_el_equipo()
    {
        var cliente = factory.CreateClient();
        var nuevo = new { fecha = 5, local = "curupay", visitante = "boca", golesLocal = 3, golesVisitante = 1 };

        var carga = await cliente.PostAsJsonAsync("/partidos", nuevo);
        var cargado = await carga.Content.ReadFromJsonAsync<Partido>();
        var partidos = await cliente.GetFromJsonAsync<Partido[]>("/equipos/boca/partidos");

        Assert.Contains(partidos!, p => p.Id == cargado!.Id && p.GolesLocal == 3);
    }
}
