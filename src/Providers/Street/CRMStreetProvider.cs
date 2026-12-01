namespace form_builder.Providers.Street;

public class CRMStreetProvider(IVerintServiceGateway verintServiceGateway) : IStreetProvider
{
    public string ProviderName => "CLOUDCRM";

    public async Task<IEnumerable<AddressSearchResult>> SearchAsync(string street)
    {
        List<AddressSearchResult> response = await verintServiceGateway.GetStreetByReference(street);

        return response ?? new List<AddressSearchResult>();
    }
}