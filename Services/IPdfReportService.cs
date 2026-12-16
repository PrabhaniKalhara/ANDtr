using ANDtrSafetyMvc.Models;

namespace ANDtrSafetyMvc.Services;

public interface IPdfReportService
{
    byte[] CreateReviewReport(Review review);
}
