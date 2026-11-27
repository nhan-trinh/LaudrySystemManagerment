using Laundry.Application.Common.Exceptions;

namespace Laundry.UnitTests.Application;

public sealed class AppExceptionTests
{
    [Fact]
    public void Constructor_ExposesStableCodeMessageAndStatusCode()
    {
        var exception = new AppException(
            "ORDER_INVALID_TRANSITION",
            "Không thể chuyển đơn hàng sang trạng thái này.",
            409);

        Assert.Equal("ORDER_INVALID_TRANSITION", exception.Code);
        Assert.Equal("Không thể chuyển đơn hàng sang trạng thái này.", exception.Message);
        Assert.Equal(409, exception.StatusCode);
    }
}
