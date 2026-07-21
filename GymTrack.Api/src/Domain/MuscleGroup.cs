using System.Text.Json.Serialization;

namespace GymTrack.Api.src.Domain
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MuscleGroup
    {
        Peito,
        Costas,
        Perna,
        Ombro,
        Biceps,
        Triceps,
        Abdomen,
        Glúteos
    }
}
