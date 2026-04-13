namespace Supabase.Storage.Extensions
{
    internal static class DownloadOptionsExtension
    {
        /// <summary>
        /// Transforms options into a query-string collection.
        /// </summary>
        /// <param name="download"></param>
        /// <returns></returns>
        internal static QueryStringCollection ToQueryCollection(this DownloadOptions download)
        {
            var query = QueryStringCollection.Parse(null);

            if (download.FileName == null)
            {
                return query;
            }
            
            query.Add("download", string.IsNullOrEmpty(download.FileName) ? "true" : download.FileName);

            return query;
        }
    }
}
