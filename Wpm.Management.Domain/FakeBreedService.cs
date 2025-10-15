using Wpm.Management.Domain.Entities;
using Wpm.Management.Domain.ValueObjects;

namespace Wpm.Management.Domain
{
    public class FakeBreedService : IBreedService
    {
        public readonly List<Breed> breeds = [
            new Breed(Guid.NewGuid(), "Beagle", new WeightRange(10m, 20m), new WeightRange(11m, 18m)),
            new Breed(Guid.NewGuid(), "Staffordshire Terrier", new WeightRange(28m, 40m), new WeightRange(24m, 34m))
            ];

        public Breed GetBreed(Guid breadId)
        {
            if (breadId == Guid.Empty) throw new ArgumentException("BreedId cannot be an empty GUID.", nameof(breadId));
            
            var result = breeds.Find(breed => breed.Id == breadId);
            return result ?? throw new KeyNotFoundException($"Breed with ID {breadId} not found.");
        }
    }
}
