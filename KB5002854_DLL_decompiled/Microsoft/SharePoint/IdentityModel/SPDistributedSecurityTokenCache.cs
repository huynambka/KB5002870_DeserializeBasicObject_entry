using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Xml;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPDistributedSecurityTokenCache : SPDistributedCache
{
	private long _minimumTokenExpirationWindow;

	private SPWfeSecurityTokenCache _weakReferenceCache;

	private SecurityTokenSerializer _serializer;

	private static bool _shouldUseWeakRefCache = SPDistributedCacheClusterConfigHelper.ShouldUseWeakRefCache();

	internal override Type ClassType => ((object)this).GetType();

	internal override string AdditionalMarker => _weakReferenceCache.AdditionalMarker;

	private bool UseWeakRefCache => _shouldUseWeakRefCache;

	internal SPDistributedSecurityTokenCache(string name, TimeSpan timeToLive, SPDistributedCacheContainerType containerType, bool encrptyData, TimeSpan minimumTokenExpirationWindow)
		: base(name, timeToLive, containerType, encrptyData)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		_minimumTokenExpirationWindow = minimumTokenExpirationWindow.Ticks;
		_weakReferenceCache = SPDistributedSecurityTokenCacheInitializer.LocalTokenCache;
		_serializer = (SecurityTokenSerializer)new SecurityTokenSerializerAdapter(FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers, MessageSecurityVersion.Default.SecurityVersion, false, new SamlSerializer(), (SecurityStateEncoder)null, (IEnumerable<Type>)null);
	}

	internal SPTokenCacheEntry GetObject(string key)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		SPTokenCacheEntry result = null;
		SPClaimsAuthenticationTimeCategory val = (SPClaimsAuthenticationTimeCategory)0;
		if (UseWeakRefCache)
		{
			ULS.SendTraceTag(909852u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)100, "Weak Reference Cache is enabled....");
			_weakReferenceCache.TryGetValue(key, out result);
		}
		else
		{
			ULS.SendTraceTag(909853u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)100, "Weak Reference Cache is disabled. Requests will always go to Distributed Cache....");
		}
		if (result == null)
		{
			SPTokenCacheEntry val2 = ((SPDistributedCache)this).GetObject<SPTokenCacheEntry>(key);
			if (val2 == null)
			{
				val = (SPClaimsAuthenticationTimeCategory)(val | 4);
			}
			else
			{
				val = (SPClaimsAuthenticationTimeCategory)(val | 5);
				result = val2;
				if (result == null)
				{
					using XmlReader xmlReader = XmlReader.Create(new StringReader(((object)val2).ToString()));
					SecurityToken securityToken = FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers.ReadToken(xmlReader);
					if (securityToken == null)
					{
						ULS.SendTraceTag(6113443u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "SPDistributedSecurityTokenCache.GetObject: Deserialized token was null. Returning null.");
						return null;
					}
					result = new SPTokenCacheEntry(securityToken);
				}
				if (result.Token.ValidTo.Ticks - DateTime.UtcNow.Ticks < _minimumTokenExpirationWindow)
				{
					val = (SPClaimsAuthenticationTimeCategory)(val | 6);
					result = null;
				}
				else if (UseWeakRefCache)
				{
					_weakReferenceCache.Add(key + ((SPDistributedCache)this).AdditionalMarker, result);
				}
			}
			SPTokenCache.RecordCacheEvent(val);
		}
		return result;
	}

	internal override SPDataCacheItemVersion Put(string key, object value)
	{
		SPTokenCacheEntry val = (SPTokenCacheEntry)((value is SPTokenCacheEntry) ? value : null);
		if (val == null)
		{
			ArgumentException ex = new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SPDistributedSecurityTokenCache.Put: Supplied value was not an SPTokenCacheEntry. Value: '{0}', Type: '{1}'.", new object[2]
			{
				(value == null) ? "Null" : value.ToString(),
				(value == null) ? "Null" : value.GetType().ToString()
			}));
			ULS.SendExceptionTag(6113472u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (Exception)ex);
			throw ex;
		}
		if (UseWeakRefCache)
		{
			ULS.SendTraceTag(909854u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)200, "Weak Reference Cache is enabled....");
			_weakReferenceCache.Add(key, val);
		}
		else
		{
			ULS.SendTraceTag(909855u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)200, "Weak Reference Cache is disabled. Requests will always go to Distributed Cache....");
		}
		val.SerializeToken(_serializer);
		return ((SPDistributedCache)this).Put(key, (object)val);
	}

	internal SPDataCacheItemVersion PutV2(string key, object value, bool isRealUser)
	{
		SPTokenCacheEntry val = (SPTokenCacheEntry)((value is SPTokenCacheEntry) ? value : null);
		if (val == null)
		{
			ArgumentException ex = new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SPDistributedSecurityTokenCache.Put: Supplied value was not an SPTokenCacheEntry. Value: '{0}', Type: '{1}'.", new object[2]
			{
				(value == null) ? "Null" : value.ToString(),
				(value == null) ? "Null" : value.GetType().ToString()
			}));
			ULS.SendExceptionTag(16873563u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (Exception)ex);
			throw ex;
		}
		if (UseWeakRefCache)
		{
			if (isRealUser)
			{
				ULS.SendTraceTag(16873564u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)200, "Weak Reference Cache is enabled....");
				_weakReferenceCache.Add(key, val);
			}
			else
			{
				ULS.SendTraceTag(16873565u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)200, "This user is a BOT, search crawler, etc. and we are not adding them to the WFE memory cache.");
			}
		}
		else
		{
			ULS.SendTraceTag(16873566u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)200, "Weak Reference Cache is disabled. Requests will always go to Distributed Cache....");
		}
		val.SerializeToken(_serializer);
		return ((SPDistributedCache)this).Put(key, (object)val);
	}
}
