using Microsoft.AspNetCore.Mvc;

namespace CoreWebAPI.Help
{
    public static class CustomValidationResponse
    {
        public static void AddCustomValidation(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e =>
                            e.Value.Errors.Count > 0 &&
                            e.Key != string.Empty &&
                            !e.Key.Equals("Item"))
                        .Select(e =>
                        {
                            string rawField = e.Key;
                            string rawError = e.Value.Errors.First().ErrorMessage;

                            string cleanField = ValidationMessageHelper.NormalizeFieldName(rawField);
                            string friendlyError = ValidationMessageHelper.GetFriendlyErrorMessage(rawError, cleanField);

                            return new
                            {
                                Field = cleanField,
                                Error = friendlyError
                            };
                        })
                        .ToList();

                    return new BadRequestObjectResult(new
                    {
                        Code = 400,
                        Status = "Error",
                        Message = "Some fields failed to process.",
                        Errors = errors
                    });
                };
            });
        }
    }
}
