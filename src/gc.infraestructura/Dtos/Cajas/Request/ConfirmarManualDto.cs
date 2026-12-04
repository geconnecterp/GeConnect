using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace gc.infraestructura.Dtos.Cajas.Request;

public sealed class ConfirmarManualDto
{
    [Required, StringLength(4)] public string caja_id { get; init; } = "";
    [Required, StringLength(15)] public string caja_nro_proceso { get; init; } = "";
    public required int caja_nro_cierre { get; init; }
    [Required, StringLength(10)] public string cta_id { get; init; } = "";
    [Required, StringLength(1)] public string tco_letra { get; init; } = "";
    [Required, RegularExpression("[0-9]{4}")] public string pv_manual { get; init; } = "";
    [Required, StringLength(3)] public string tco_id { get; init; } = "";
    [Required, RegularExpression("[0-9]{1,8}")] public string numero_manual { get; init; } = "";
    public required DateOnly fecha_emision { get; init; }
    [StringLength(2)] public string afip_id { get; init; } = "";
    [StringLength(2)] public string tdoc_id { get; init; } = "";
    [StringLength(15)] public string cta_documento { get; init; } = "";
    [StringLength(60)] public string cta_denominacion { get; init; } = "";
    [StringLength(80)] public string cta_domicilio { get; init; } = "";
    [Required, JsonConverter(typeof(ArrayCalculadoConverter))] public string json_p { get; init; } = "";
    [Required, JsonConverter(typeof(ArrayCalculadoConverter))] public string json_subtotal { get; init; } = "";
}

// El SP de cálculo es dueño del detalle. Transportar los arrays sin remapear sus filas.
public sealed class ArrayCalculadoConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray) throw new JsonException("Se esperaba un array de cálculo.");
        using var doc = JsonDocument.ParseValue(ref reader);
        return doc.RootElement.GetRawText();
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteRawValue(value);
}
