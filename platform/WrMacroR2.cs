namespace l99.fanuc;

public partial class Platform
{
    public Task<dynamic> WrMacroR2Async(int number, double value, CancellationToken cancellationToken = default) =>
        Task.FromResult<dynamic>(WrMacroR2(number, value, cancellationToken));

    public dynamic WrMacroR2(int number, double value, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Macro values must be finite numbers.");
        }

        double[] macro = [value];
        int count = macro.Length;
        var ndr = _nativeDispatch(
            () => (Focas.focas_ret)Focas.cnc_wrmacror2(_handle, number, ref count, macro),
            cancellationToken: cancellationToken);
        if (ndr.RC == Focas.EW_OK && count != macro.Length)
        {
            throw new InvalidOperationException($"FANUC wrote {count} macro values when {macro.Length} was requested.");
        }

        var nr = new
        {
            @null = false,
            method = "cnc_wrmacror2",
            invocationMs = ndr.ElapsedMilliseconds,
            doc = $"{_docBasePath}/ncdata/cnc_wrmacror2",
            success = ndr.RC == Focas.EW_OK,
            rc = ndr.RC,
            request = new { number, numberOfVariables = macro.Length, macro },
            response = new { numberOfVariables = count }
        };

        _logger.Trace($"Platform invocation result:\n{JObject.FromObject(nr)}");
        return ToPublicResponse(nr);
    }
}
