using System;

namespace Supabase.Storage.Extensions
{
	internal static class TransformOptionsExtension
	{
        /// <summary>
        /// Transforms options into a query-string collection.
        /// </summary>
        /// <param name="transform"></param>
        /// <returns></returns>
        internal static QueryStringCollection ToQueryCollection(this TransformOptions transform)
        {
            var query = QueryStringCollection.Parse(null);

            if (transform.Width != null)
                query.Add("width", transform.Width.ToString());

            if (transform.Height != null)
                query.Add("height", transform.Height.ToString());

            if (transform.Format != null)
                query.Add("format", transform.Format);

            var mapResizeTo = Supabase.Core.Helpers.GetMappedToAttr(transform.Resize);
            query.Add("resize", mapResizeTo.Mapping);

            query.Add("quality", transform.Quality.ToString());

            return query;
        }
    }
}
