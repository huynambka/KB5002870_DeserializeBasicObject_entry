using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class CertificateSynchronizer
{
	private static readonly TimeSpan CertificateSyncTimeout = TimeSpan.FromDays(10.0);

	private readonly Database db;

	private readonly KeyStore keystore;

	private readonly ICertificateFactory certificateFactory;

	internal CertificateSynchronizer(ISqlSessionWrapper sqlSession, IKeyStoreFactory keyStoreFactory, ICertificateFactory certificateFactory)
	{
		db = new Database(sqlSession);
		keystore = new KeyStore(keyStoreFactory.Create(), certificateFactory);
		this.certificateFactory = certificateFactory;
	}

	internal void Synchronize(string farmSecretName, SecureString certificatePassword)
	{
		SaveNewCertificatesToDatabase(farmSecretName, certificatePassword);
		UpdateKeystoreWithNewCertificatesFromDatabase(certificatePassword);
		DeleteDeprecatedCertificatesInKeystore();
	}

	internal bool NeedsSynchronization()
	{
		if (!UnsynchedThumbprints().Any() && !NewCertificates().Any())
		{
			return DeprecatedCertificates().Any();
		}
		return true;
	}

	internal void CreateCertificate(Guid tenant, string farmLabel)
	{
		db.CheckCertificateCreationLockForTenant(tenant, DateTime.UtcNow - CertificateSyncTimeout);
		ICertificateWrapper certificateWrapper = certificateFactory.IssueSelfSigned(tenant, farmLabel);
		db.InsertCertificate(tenant, certificateWrapper.Thumbprint);
		keystore.Store(certificateWrapper);
	}

	private void SaveNewCertificatesToDatabase(string farmSecretName, SecureString certificatePassword)
	{
		foreach (string item in UnsynchedThumbprints())
		{
			ULS.SendTraceTag(6651911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Exporting content push encryption certificate with thumbprint {0} from keystore to database", item);
			byte[] cert = keystore.Export(item, certificatePassword);
			db.UpdateCertificate(item, cert, "farm:" + farmSecretName, string.Empty);
		}
	}

	private void UpdateKeystoreWithNewCertificatesFromDatabase(SecureString certificatePassword)
	{
		foreach (DatabaseCertificate item in NewCertificates())
		{
			ULS.SendTraceTag(6651912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Importing content push encryption certificate with thumbprint {0} from database to keystore", item.Thumbprint);
			keystore.Import(item.Certificate, certificatePassword);
		}
	}

	private void DeleteDeprecatedCertificatesInKeystore()
	{
		foreach (ICertificateWrapper item in DeprecatedCertificates())
		{
			ULS.SendTraceTag(6651913u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Deleting content push encryption certificate with thumbprint {0} from keystore (does not exist in database)", item.Thumbprint);
			keystore.Delete(item);
		}
	}

	private IList<string> UnsynchedThumbprints()
	{
		List<string> list = new List<string>();
		foreach (string item in db.GetThumbprintsMissingCertificate())
		{
			if (keystore.HasThumbprint(item))
			{
				list.Add(item);
			}
		}
		ULS.SendTraceTag(7124248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push Encryption: Found {0} unsynced thumbprints (certificates originating here, but that doesn't exist in database)", list.Count);
		return list;
	}

	private IList<DatabaseCertificate> NewCertificates()
	{
		List<DatabaseCertificate> list = new List<DatabaseCertificate>();
		foreach (DatabaseCertificate certificate in db.GetCertificates())
		{
			if (!keystore.HasThumbprint(certificate.Thumbprint))
			{
				list.Add(certificate);
			}
		}
		ULS.SendTraceTag(7124249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push Encryption: Found {0} unsynced certificates (certificates created by others that are not in our keystore)", list.Count);
		return list;
	}

	private IList<ICertificateWrapper> DeprecatedCertificates()
	{
		List<ICertificateWrapper> list = new List<ICertificateWrapper>();
		foreach (ICertificateWrapper certificate in keystore.GetCertificates())
		{
			if (!db.HasThumbprint(certificate.Thumbprint))
			{
				list.Add(certificate);
			}
		}
		ULS.SendTraceTag(7124250u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Content Push Encryption: Found {0} deprecated certificates (certificates in our keystore that are deleted in the database)", list.Count);
		return list;
	}
}
