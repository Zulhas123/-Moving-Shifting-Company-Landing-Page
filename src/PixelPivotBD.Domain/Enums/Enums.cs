namespace PixelPivotBD.Domain.Enums;

/// <summary>Which on-page widget produced a <see cref="Entities.Lead"/>.</summary>
public enum LeadSource
{
    ContactForm = 0,
    QuoteRequest = 1,
    CallbackRequest = 2,
    FreeConsultation = 3,
    ExitIntentOffer = 4,
    PricingPlan = 5,
    BrochureDownload = 6,
    LiveChat = 7
}

/// <summary>Sales pipeline stage for a captured lead.</summary>
public enum LeadStatus
{
    New = 0,
    Contacted = 1,
    Qualified = 2,
    Quoted = 3,
    Won = 4,
    Lost = 5,
    Spam = 6
}

/// <summary>Classification for uploaded media-library assets.</summary>
public enum MediaType
{
    Image = 0,
    Video = 1,
    Document = 2,
    Other = 3
}
