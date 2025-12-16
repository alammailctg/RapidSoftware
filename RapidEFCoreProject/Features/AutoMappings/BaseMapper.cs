using AutoMapper;

namespace RapidEFCoreProject.Features.AutoMappings
{
    public static class BaseMapper
    {
        public static TView ConvertToView<TModel, TView>(this TModel model, IMapper mapper)
        {
            return mapper.Map<TModel, TView>(model);
        }

        public static IEnumerable<TView> ConvertToViews<TModel, TView>(this IEnumerable<TModel> models, IMapper mapper)
        {
            return mapper.Map<IEnumerable<TModel>, IEnumerable<TView>>(models);
        }
    }
}
