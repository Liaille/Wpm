using Wpm.Management.Domain.Entities;
using Wpm.Management.Domain.ValueObjects;
using Wpm.SharedKernel;

namespace Wpm.Management.Domain.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Pet_should_be_equal()
        {
            var id = Guid.NewGuid();
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet1 = new Pet(id, "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            var pet2 = new Pet(id, "Nina", 10, "Three-color", SexOfPet.Female, breedId);

            Assert.IsTrue(pet1.Equals(pet2));
        }

        [TestMethod]
        public void Pet_should_be_equal_using_operators()
        {
            var id = Guid.NewGuid();
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet1 = new Pet(id, "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            var pet2 = new Pet(id, "Nina", 10, "Three-color", SexOfPet.Female, breedId);

            Assert.IsTrue(pet1 == pet2);
        }

        [TestMethod]
        public void Pet_should_not_be_equal_using_operators()
        {
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();

            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet1 = new Pet(id1, "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            var pet2 = new Pet(id2, "Nina", 10, "Three-color", SexOfPet.Female, breedId);

            Assert.IsTrue(pet1 != pet2);
        }

        [TestMethod]
        public void Weight_should_be_equal()
        {
            var w1 = new Weight(20.5m);
            var w2 = new Weight(20.5m);

            Assert.IsTrue(w1 == w2);
        }

        [TestMethod]
        public void WeightRange_should_be_equal()
        {
            var wr1 = new WeightRange(10.5m, 20.5m);
            var wr2 = new WeightRange(10.5m, 20.5m);

            Assert.IsTrue(wr1 == wr2);
        }

        [TestMethod]
        public void BreedId_should_be_valid()
        {
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            
            Assert.IsNotNull(breedId);
        }
        
        [TestMethod]
        public void BreedId_should_not_be_valid()
        {
            var breedService = new FakeBreedService();

            Assert.ThrowsException<KeyNotFoundException>(() => 
                new BreedId(Guid.NewGuid(), breedService)
            );
        }

        [TestMethod]
        public void WeightClass_should_be_ideal()
        {
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet = new Pet(Guid.NewGuid(), "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            pet.SetWeight(10, breedService);

            Assert.IsTrue(pet.WeightClass == WeightClass.Ideal);
        }

        [TestMethod]
        public void WeightClass_should_be_underweight()
        {
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet = new Pet(Guid.NewGuid(), "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            pet.SetWeight(8, breedService);

            Assert.IsTrue(pet.WeightClass == WeightClass.Underweight);
        }

        [TestMethod]
        public void WeightClass_should_be_overweight()
        {
            var breedService = new FakeBreedService();
            var breedId = new BreedId(breedService.breeds[0].Id, breedService);
            var pet = new Pet(Guid.NewGuid(), "Gianni", 13, "Three-color", SexOfPet.Male, breedId);
            pet.SetWeight(25, breedService);

            Assert.IsTrue(pet.WeightClass == WeightClass.Overweight);
        }
    }
}
