using System.Collections.Generic;

namespace SDE.CiudadAbierta
{
    // The shared Xamarin.Forms project depends on this contract, not Android APIs.
    public interface ICitizenCaseRepository
    {
        void Initialize(IEnumerable<CitizenCase> existingCases);
        List<CitizenCase> Read(string search);
        void Insert(CitizenCase item);
    }
}
