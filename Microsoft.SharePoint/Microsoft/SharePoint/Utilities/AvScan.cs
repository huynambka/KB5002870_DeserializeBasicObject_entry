using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010CD RID: 4301
	internal static class AvScan
	{
		// Token: 0x0600AD48 RID: 44360 RVA: 0x00459A44 File Offset: 0x00457C44
		internal static AvStatus VirusScanForRoundtripIfNeeded(SPFile spFile, Roundtrip roundtrip, CobaltFilePartition file)
		{
			if (file.CellSchemaIsGenericFda != null && file.CellSchemaIsGenericFda.Value)
			{
				return null;
			}
			SPWebApplication webApplication = spFile.Web.Site.WebApplication;
			SPAntivirusSettings antivirusSettings = webApplication.WebService.AntivirusSettings;
			AvStatus avStatus = new AvStatus(antivirusSettings.VendorId, spFile.VirusInfoEx, spFile, spFile.Web);
			if (roundtrip.Requests.Count<Request>() != 1)
			{
				throw new InvalidOperationException("Attempting to run virus scanning on results of not 1 request.");
			}
			if (!roundtrip.Requests.First<Request>().CompletedSuccessfully)
			{
				throw new InvalidOperationException("Attempting to run virus scanning on results of a failed request.");
			}
			using (IEnumerator<Request> enumerator = roundtrip.Requests.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Request request = enumerator.Current;
					PutChangesRequest putChangesRequest = request as PutChangesRequest;
					if (putChangesRequest != null)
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
								TheFilter = new FilterAnd(new FilterDataElementType(DataElementType.ObjectDataBlob, Filter.UnsupportedBehavior.Fail), new FilterDataElementIds(putChangesRequest.Output.DataElementsAdd, Filter.UnsupportedBehavior.Fail), Filter.UnsupportedBehavior.Fail)
							};
							roundtrip2.Execute();
							bool flag = false;
							foreach (ObjectDataBlob objectDataBlob in from odb in queryChangesRequest.ResponseDataElementCollection.OfType<ObjectDataBlob>()
								where odb.State is ObjectDataBlobStateFullData
								select odb)
							{
								avStatus.ThrowIfInfected(objectDataBlob.Id);
								if (avStatus.SignatureIsNotCurrent(objectDataBlob.Id))
								{
									flag = true;
									avStatus.Scan(objectDataBlob.Id, (objectDataBlob.State as ObjectDataBlobStateFullData).Data, true);
								}
							}
							if (flag)
							{
								Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Scanned ODBs.");
							}
							return avStatus;
						}
					}
					else
					{
						QueryChangesRequest queryChangesRequest2 = request as QueryChangesRequest;
						if (queryChangesRequest2 != null && antivirusSettings.DownloadScanEnabled)
						{
							Log.Write(ComponentId.SharePointAvScanning, Log.Level.Verbose, "Performing AV for QueryChanges.");
							HashSet<DataElementId> hashSet = new HashSet<DataElementId>();
							foreach (DataElement dataElement in roundtrip.ResponseDataElementCollection.Where<DataElement>((DataElement de) => de is ObjectDataBlob || de is ObjectDataBlobFragment))
							{
								ObjectDataBlobFragment objectDataBlobFragment = dataElement as ObjectDataBlobFragment;
								if (objectDataBlobFragment != null)
								{
									avStatus.ThrowIfInfected(objectDataBlobFragment.FragmentOf);
									if (avStatus.SignatureIsNotCurrent(objectDataBlobFragment.FragmentOf))
									{
										hashSet.Add(objectDataBlobFragment.FragmentOf);
									}
								}
								else
								{
									ObjectDataBlob objectDataBlob2 = dataElement as ObjectDataBlob;
									if (objectDataBlob2.State is ObjectDataBlobStateFullData)
									{
										avStatus.ThrowIfInfected(objectDataBlob2.Id);
										if (avStatus.SignatureIsNotCurrent(objectDataBlob2.Id))
										{
											avStatus.Scan(objectDataBlob2.Id, (objectDataBlob2.State as ObjectDataBlobStateFullData).Data, false);
										}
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
									TheFilter = new FilterDataElementIds(ImmutableList.CreateRange<DataElementId>(hashSet), Filter.UnsupportedBehavior.Fail)
								};
								roundtrip3.Execute();
								roundtrip3.ThrowIfAnyError();
								foreach (ObjectDataBlob objectDataBlob3 in roundtrip3.ResponseDataElementCollection.OfType<ObjectDataBlob>())
								{
									if (!(objectDataBlob3.State is ObjectDataBlobStateFullData))
									{
										Log.Write(ComponentId.SharePointAvScanning, Log.Level.Error, "Failed to fetch an ODB's data for AV.");
										throw new SPException("Error fetching data for virus scanning.", SPAntivirusSettings.HResultFromStatus(SPVirusCheckStatus.Timeout));
									}
									avStatus.Scan(objectDataBlob3.Id, (objectDataBlob3.State as ObjectDataBlobStateFullData).Data, false);
								}
							}
							avStatus.UpdateFileVirusInfo(false);
							return avStatus;
						}
					}
				}
			}
			return avStatus;
		}
	}
}
