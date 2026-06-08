using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal static class AvScan
{
	internal static AvStatus VirusScanForRoundtripIfNeeded(SPFile spFile, Roundtrip roundtrip, CobaltFilePartition file)
	{
		if (file.CellSchemaIsGenericFda.HasValue && file.CellSchemaIsGenericFda.Value)
		{
			return null;
		}
		SPWebApplication webApplication = spFile.Web.Site.WebApplication;
		SPAntivirusSettings antivirusSettings = webApplication.WebService.AntivirusSettings;
		AvStatus avStatus = new AvStatus(antivirusSettings.VendorId, spFile.VirusInfoEx, spFile, spFile.Web);
		if (roundtrip.Requests.Count() != 1)
		{
			throw new InvalidOperationException("Attempting to run virus scanning on results of not 1 request.");
		}
		if (!roundtrip.Requests.First().CompletedSuccessfully)
		{
			throw new InvalidOperationException("Attempting to run virus scanning on results of a failed request.");
		}
		using (IEnumerator<Request> enumerator = roundtrip.Requests.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Request current = enumerator.Current;
				if (current is PutChangesRequest putChangesRequest)
				{
					if (antivirusSettings.UploadScanEnabled)
					{
						Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Performing AV for PutChanges.");
						if (putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.Partial)
						{
							throw new InvalidOperationException("Can't run anti-virus on a partial request that's not the last partial.");
						}
						Roundtrip roundtrip2 = file.CobaltEndpoint.CreateRoundtrip();
						QueryChangesRequest queryChangesRequest = roundtrip2.QueryChanges();
						queryChangesRequest.Input = new QueryChangesRequest.InputType
						{
							TheFilter = new FilterAnd(new FilterDataElementType(DataElementType.ObjectDataBlob), new FilterDataElementIds(putChangesRequest.Output.DataElementsAdd))
						};
						roundtrip2.Execute();
						bool flag = false;
						foreach (ObjectDataBlob item in from odb in queryChangesRequest.ResponseDataElementCollection.OfType<ObjectDataBlob>()
							where odb.State is ObjectDataBlobStateFullData
							select odb)
						{
							avStatus.ThrowIfInfected(item.Id);
							if (avStatus.SignatureIsNotCurrent(item.Id))
							{
								flag = true;
								avStatus.Scan(item.Id, (item.State as ObjectDataBlobStateFullData).Data, forUpload: true);
							}
						}
						if (flag)
						{
							Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Scanned ODBs.");
						}
						return avStatus;
					}
				}
				else if (current is QueryChangesRequest && antivirusSettings.DownloadScanEnabled)
				{
					Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Performing AV for QueryChanges.");
					HashSet<DataElementId> hashSet = new HashSet<DataElementId>();
					ObjectDataBlobFragment objectDataBlobFragment = null;
					foreach (DataElement item2 in roundtrip.ResponseDataElementCollection.Where((DataElement de) => de is ObjectDataBlob || de is ObjectDataBlobFragment))
					{
						if (item2 is ObjectDataBlobFragment objectDataBlobFragment2)
						{
							avStatus.ThrowIfInfected(objectDataBlobFragment2.FragmentOf);
							if (avStatus.SignatureIsNotCurrent(objectDataBlobFragment2.FragmentOf))
							{
								hashSet.Add(objectDataBlobFragment2.FragmentOf);
							}
							continue;
						}
						ObjectDataBlob objectDataBlob = item2 as ObjectDataBlob;
						if (objectDataBlob.State is ObjectDataBlobStateFullData)
						{
							avStatus.ThrowIfInfected(objectDataBlob.Id);
							if (avStatus.SignatureIsNotCurrent(objectDataBlob.Id))
							{
								avStatus.Scan(objectDataBlob.Id, (objectDataBlob.State as ObjectDataBlobStateFullData).Data, forUpload: false);
							}
						}
					}
					if (hashSet.Count > 0)
					{
						Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Fetching ODBs for fragments for AV.");
						Roundtrip roundtrip3 = file.CobaltEndpoint.CreateRoundtrip();
						QueryChangesRequest queryChangesRequest3 = roundtrip3.QueryChanges();
						queryChangesRequest3.Input = new QueryChangesRequest.InputType
						{
							TheFilter = new FilterDataElementIds(ImmutableList.CreateRange<DataElementId>((IEnumerable<DataElementId>)hashSet))
						};
						roundtrip3.Execute();
						roundtrip3.ThrowIfAnyError();
						foreach (ObjectDataBlob item3 in roundtrip3.ResponseDataElementCollection.OfType<ObjectDataBlob>())
						{
							if (!(item3.State is ObjectDataBlobStateFullData))
							{
								Log.Write(ComponentId.SharePointAvScanning, Log.Level.Error, "Failed to fetch an ODB's data for AV.");
								throw new SPException("Error fetching data for virus scanning.", SPAntivirusSettings.HResultFromStatus(SPVirusCheckStatus.Timeout));
							}
							avStatus.Scan(item3.Id, (item3.State as ObjectDataBlobStateFullData).Data, forUpload: false);
						}
					}
					avStatus.UpdateFileVirusInfo(upload: false);
					return avStatus;
				}
			}
		}
		return avStatus;
	}
}
