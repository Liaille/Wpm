using Wpm.Clinic.Domain.Entities;
using Wpm.Clinic.Domain.ValueObjects;

namespace Wpm.Clinic.Domain.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Consultation_should_be_open()
        {
            var c = new Consultation(Guid.NewGuid());

            Assert.IsTrue(c.Status == ConsultationStatus.Open);
        }

        [TestMethod]
        public void Consultation_should_not_have_ended_timestamp()
        {
            var c = new Consultation(Guid.NewGuid());

            Assert.IsNull(c.When.EndedAt);
        }

        [TestMethod]
        public void Consultation_should_not_end_when_missing_data()
        {
            var c = new Consultation(Guid.NewGuid());

            Assert.ThrowsException<InvalidOperationException>(c.End);
        }

        [TestMethod]
        public void Consultation_should_end_with_complete_data()
        {
            var c = new Consultation(Guid.NewGuid());

            c.SetTreatment("Treatment");
            c.SetDiagnosis("Diagnosis");
            c.SetWeight(18.5m);
            c.End();
            
            Assert.IsTrue(c.Status == ConsultationStatus.Closed);
        }

        [TestMethod]
        public void Consultation_should_not_allow_weight_updates_when_closed()
        {
            var c = new Consultation(Guid.NewGuid());

            c.SetTreatment("Treatment");
            c.SetDiagnosis("Diagnosis");
            c.SetWeight(18.5m);
            c.End();

            Assert.ThrowsException<InvalidOperationException>(() => c.SetWeight(19.2m));
        }

        [TestMethod]
        public void Consultation_should_not_allow_diagnosis_updates_when_closed()
        {
            var c = new Consultation(Guid.NewGuid());

            c.SetTreatment("Treatment");
            c.SetDiagnosis("Diagnosis");
            c.SetWeight(18.5m);
            c.End();

            Assert.ThrowsException<InvalidOperationException>(() => c.SetDiagnosis("New Diagnosis"));
        }

        [TestMethod]
        public void Consultation_should_not_allow_treatment_updates_when_closed()
        {
            var c = new Consultation(Guid.NewGuid());

            c.SetTreatment("Treatment");
            c.SetDiagnosis("Diagnosis");
            c.SetWeight(18.5m);
            c.End();

            Assert.ThrowsException<InvalidOperationException>(() => c.SetTreatment("New Treatment"));
        }

        [TestMethod]
        public void Consultation_should_administer_drug()
        {
            DrugId drugId = Guid.NewGuid();
            var c = new Consultation(Guid.NewGuid());

            c.AdministerDrug(drugId, new Dose(1, UnitOfMeasure.tablet));

            Assert.IsTrue(c.AdministeredDrugs.Count == 1);
            Assert.IsTrue(c.AdministeredDrugs.First().DrugId == drugId);
        }

        [TestMethod]
        public void Consultation_should_register_vitalsigns()
        {
            var c = new Consultation(Guid.NewGuid());
            IEnumerable<VitalSigns> vitalSigns = [new VitalSigns(DateTime.UtcNow, 38.8m, 100, 120)];

            c.RegisterVitalSigns(vitalSigns);

            Assert.IsTrue(c.VitalSignReadings.Count == 1);
            Assert.IsTrue(c.VitalSignReadings.First() == vitalSigns.First());
        }

        [TestMethod]
        public void DateTimeRange_should_not_be_valid()
        {
            var theDate = new DateTime(2027, 12, 24, 22, 0, 0);

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new DateTimeRange(theDate.AddMinutes(10), theDate));
        }

        [TestMethod]
        public void DateTimeRange_should_be_ongoing()
        {
            var theDate = new DateTime(2027, 12, 24, 22, 0, 0);
            var dr1 = new DateTimeRange(theDate);

            Assert.AreEqual("Ongoing", dr1.Duration);
        }

        [TestMethod]
        public void DateTimeRange_should_be_equals()
        {
            var theDate = new DateTime(2027, 12, 24, 22, 0, 0);
            var dr1 = new DateTimeRange(theDate);
            var dr2 = new DateTimeRange(theDate);
            
            Assert.AreEqual(dr1, dr2);
        }
    }
}
