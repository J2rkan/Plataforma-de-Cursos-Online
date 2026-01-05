using Microsoft.Extensions.DependencyInjection;

namespace CoursePlatform.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Services will be registered here later (e.g., CourseService, LessonService)
            return services;
        }
    }
}
