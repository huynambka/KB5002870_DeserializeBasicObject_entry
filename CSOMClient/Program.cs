using System;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;

namespace CSOMClient
{
    internal class Program
    {
        private const string DefaultSiteUrl = "http://sp01/";
        private const string DefaultCabPath = @"D:\Research\KB5002870\CSOM\CSOMClient\bin\Debug\downloaded-package-wf.cab";
        private const string DefaultPackageId = "0x01";
        private const string DefaultUser = "sp_farm";
        private const string DefaultPassword = "Windows1";
        private const string DefaultDomain = "SP19";

        private static int Main(string[] args)
        {
            string siteUrl = GetArg(args, "--site", DefaultSiteUrl);
            string cabPath = GetArg(args, "--cab", DefaultCabPath);
            string packageId = GetArg(args, "--package", DefaultPackageId);
            string user = GetArg(args, "--user", DefaultUser);
            string password = GetArg(args, "--password", DefaultPassword);
            string domain = GetArg(args, "--domain", DefaultDomain);

            try
            {
                using (ClientContext context = new ClientContext(siteUrl))
                {
                    context.Credentials = new NetworkCredential(user, password, domain);
                    context.RequestTimeout = 10 * 60 * 1000;

                    TaxonomySession session = TaxonomySession.GetTaxonomySession(context);
                    context.Load(session, s => s.TermStores);
                    context.ExecuteQuery();

                    if (session.TermStores == null || session.TermStores.Count == 0)
                    {
                        Console.WriteLine("No term stores available.");
                        return 0;
                    }

                    TermStore termStore = session.TermStores[0];

                    if (!System.IO.File.Exists(cabPath))
                    {
                        Console.Error.WriteLine("Cab file not found: {0}", cabPath);
                        return 1;
                    }

                    Console.WriteLine("Site: {0}", siteUrl);
                    Console.WriteLine("User: {0}\\{1}", domain, user);
                    Console.WriteLine("TermStore: {0}", termStore.Name);
                    Console.WriteLine("TermStore Id: {0}", termStore.Id);
                    Console.WriteLine("Uploading package: {0} from {1}", packageId, cabPath);

                    using (FileStream input = new FileStream(cabPath, FileMode.Open, FileAccess.Read))
                    {
                        termStore.UploadPackages(packageId, input, string.Empty, 0);
                        context.ExecuteQuery();
                    }

                    Console.WriteLine("Upload complete.");
                }

                return 0;
            }
            catch (ServerException ex)
            {
                Console.Error.WriteLine("ServerException: {0}", ex.Message);
                Console.Error.WriteLine("TypeName: {0}", ex.ServerErrorTypeName);
                Console.Error.WriteLine("Code: {0}", ex.ServerErrorCode);
                Console.Error.WriteLine("TraceCorrelationId: {0}", ex.ServerErrorTraceCorrelationId);
                Console.Error.WriteLine(ex);
                return 2;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 2;
            }
        }


        private static string GetArg(string[] args, string name, string defaultValue)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }
            return defaultValue;
        }
    }
}
