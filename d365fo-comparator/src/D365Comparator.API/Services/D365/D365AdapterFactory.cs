namespace D365Comparator.API.Services.D365;

public enum D365AccessMode { OData, XppRest }

public class D365AdapterFactory
{
    private readonly ODataClient _odata;
    private readonly XppRestClient _xpp;

    public D365AdapterFactory(ODataClient odata, XppRestClient xpp)
    {
        _odata = odata;
        _xpp = xpp;
    }

    public ID365DataClient Get(D365AccessMode mode) => mode switch
    {
        D365AccessMode.OData   => _odata,
        D365AccessMode.XppRest => _xpp,
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
}
