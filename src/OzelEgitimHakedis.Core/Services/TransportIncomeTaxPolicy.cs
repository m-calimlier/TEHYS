using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public static class TransportIncomeTaxPolicy
{
    // Old records still calculate from their saved rate and cent adjustment.
    public static ProgressPaymentInput ForNewPayment(ProgressPaymentInput input)
    {
        var additional = input.AdditionalDeductions;
        var cents = input.CentAdjustments;
        if (additional is { IncomeTaxRate: not 0m })
        {
            additional = additional with { IncomeTaxRate = 0m };
            if (additional == new AdditionalDeductions()) additional = null;
        }
        if (cents is { IncomeTax: not 0m })
            cents = cents with { IncomeTax = 0m };
        return input with { AdditionalDeductions = additional, CentAdjustments = cents };
    }
}
