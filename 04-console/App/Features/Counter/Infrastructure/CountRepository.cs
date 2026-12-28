using ABox.Serialization.Converters;
using ABox.Vsa.Infrastructure;
using Terminal.App.Features.Counter.Domain;

namespace Terminal.App.Features.Counter.Infrastructure;

public sealed class CountRepository(ISerializer serializer): JsonFileRepository<Count, string>(serializer, "Data/Counts");
