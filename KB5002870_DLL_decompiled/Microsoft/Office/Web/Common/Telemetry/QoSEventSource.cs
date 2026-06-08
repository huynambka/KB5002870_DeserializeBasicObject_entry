using System;
using System.Diagnostics.Tracing;

namespace Microsoft.Office.Web.Common.Telemetry;

[EventSource(Name = "Microsoft-OfficeOnline-Telemetry-Qos")]
public class QoSEventSource : EventSource
{
	private static readonly QoSEventSource _instance = new QoSEventSource();

	public static QoSEventSource Instance => _instance;

	[Event(1, Version = 1, Level = EventLevel.Informational)]
	public unsafe void WriteQoSSessionInfo(string allowEarlyFeatures, string application, string applicationLcid, string applicationMode, string applicationModeExtended, string arrVersion, string browser, string browserLcid, string browserMajorVersion, string browserMinorVersion, string clientVersion, string deviceName, string documentSessionId, string errorsJson, string fileExtension, string flightsJson, string host, string hostDatacenterHint, string isAnonymousUser, string isBasicEditingSession, string isBusinessUser, string isEduUser, string os, string osMajorVersion, string osMinorVersion, string pillarsJson, string ring, string time, string wacDatacenter, string wacSessionId, string wfeVersion, string dssVersion, string recordId, string failureContext, string data, string customDimensions, string durationMs)
	{
		int num = 0;
		EventData* ptr = stackalloc EventData[37];
		checked
		{
			fixed (char* valuePtr = allowEarlyFeatures)
			{
				fixed (char* valuePtr2 = application)
				{
					fixed (char* valuePtr3 = applicationLcid)
					{
						fixed (char* valuePtr4 = applicationMode)
						{
							fixed (char* valuePtr5 = applicationModeExtended)
							{
								fixed (char* valuePtr6 = arrVersion)
								{
									fixed (char* valuePtr7 = browser)
									{
										fixed (char* valuePtr8 = browserLcid)
										{
											fixed (char* valuePtr9 = browserMajorVersion)
											{
												fixed (char* valuePtr10 = browserMinorVersion)
												{
													fixed (char* valuePtr11 = clientVersion)
													{
														fixed (char* valuePtr12 = deviceName)
														{
															fixed (char* valuePtr13 = documentSessionId)
															{
																fixed (char* valuePtr14 = errorsJson)
																{
																	fixed (char* valuePtr15 = fileExtension)
																	{
																		fixed (char* valuePtr16 = flightsJson)
																		{
																			fixed (char* valuePtr17 = host)
																			{
																				fixed (char* valuePtr18 = hostDatacenterHint)
																				{
																					fixed (char* valuePtr19 = isAnonymousUser)
																					{
																						fixed (char* valuePtr20 = isBasicEditingSession)
																						{
																							fixed (char* valuePtr21 = isBusinessUser)
																							{
																								fixed (char* valuePtr22 = isEduUser)
																								{
																									fixed (char* valuePtr23 = os)
																									{
																										fixed (char* valuePtr24 = osMajorVersion)
																										{
																											fixed (char* valuePtr25 = osMinorVersion)
																											{
																												fixed (char* valuePtr26 = pillarsJson)
																												{
																													fixed (char* valuePtr27 = ring)
																													{
																														fixed (char* valuePtr28 = time)
																														{
																															fixed (char* valuePtr29 = wacDatacenter)
																															{
																																fixed (char* valuePtr30 = wacSessionId)
																																{
																																	fixed (char* valuePtr31 = wfeVersion)
																																	{
																																		fixed (char* valuePtr32 = dssVersion)
																																		{
																																			fixed (char* valuePtr33 = recordId)
																																			{
																																				fixed (char* valuePtr34 = failureContext)
																																				{
																																					fixed (char* valuePtr35 = data)
																																					{
																																						fixed (char* valuePtr36 = customDimensions)
																																						{
																																							fixed (char* valuePtr37 = durationMs)
																																							{
																																								AddStringToData(ptr, num++, allowEarlyFeatures, valuePtr);
																																								AddStringToData(ptr, num++, application, valuePtr2);
																																								AddStringToData(ptr, num++, applicationLcid, valuePtr3);
																																								AddStringToData(ptr, num++, applicationMode, valuePtr4);
																																								AddStringToData(ptr, num++, applicationModeExtended, valuePtr5);
																																								AddStringToData(ptr, num++, arrVersion, valuePtr6);
																																								AddStringToData(ptr, num++, browser, valuePtr7);
																																								AddStringToData(ptr, num++, browserLcid, valuePtr8);
																																								AddStringToData(ptr, num++, browserMajorVersion, valuePtr9);
																																								AddStringToData(ptr, num++, browserMinorVersion, valuePtr10);
																																								AddStringToData(ptr, num++, clientVersion, valuePtr11);
																																								AddStringToData(ptr, num++, deviceName, valuePtr12);
																																								AddStringToData(ptr, num++, documentSessionId, valuePtr13);
																																								AddStringToData(ptr, num++, errorsJson, valuePtr14);
																																								AddStringToData(ptr, num++, fileExtension, valuePtr15);
																																								AddStringToData(ptr, num++, flightsJson, valuePtr16);
																																								AddStringToData(ptr, num++, host, valuePtr17);
																																								AddStringToData(ptr, num++, hostDatacenterHint, valuePtr18);
																																								AddStringToData(ptr, num++, isAnonymousUser, valuePtr19);
																																								AddStringToData(ptr, num++, isBasicEditingSession, valuePtr20);
																																								AddStringToData(ptr, num++, isBusinessUser, valuePtr21);
																																								AddStringToData(ptr, num++, isEduUser, valuePtr22);
																																								AddStringToData(ptr, num++, os, valuePtr23);
																																								AddStringToData(ptr, num++, osMajorVersion, valuePtr24);
																																								AddStringToData(ptr, num++, osMinorVersion, valuePtr25);
																																								AddStringToData(ptr, num++, pillarsJson, valuePtr26);
																																								AddStringToData(ptr, num++, ring, valuePtr27);
																																								AddStringToData(ptr, num++, time, valuePtr28);
																																								AddStringToData(ptr, num++, wacDatacenter, valuePtr29);
																																								AddStringToData(ptr, num++, wacSessionId, valuePtr30);
																																								AddStringToData(ptr, num++, wfeVersion, valuePtr31);
																																								AddStringToData(ptr, num++, dssVersion, valuePtr32);
																																								AddStringToData(ptr, num++, recordId, valuePtr33);
																																								AddStringToData(ptr, num++, failureContext, valuePtr34);
																																								AddStringToData(ptr, num++, data, valuePtr35);
																																								AddStringToData(ptr, num++, customDimensions, valuePtr36);
																																								AddStringToData(ptr, num++, durationMs, valuePtr37);
																																								Log.ShipAssertTag(37037784u, (LogCategory)913, num == 37, $"QoSSessionInfo field count [Expected:{37}, Actual:{num}]");
																																								WriteEventCore(1, 37, ptr);
																																							}
																																						}
																																					}
																																				}
																																			}
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	[Event(2, Version = 1, Level = EventLevel.Informational)]
	public unsafe void WriteQoSSessionCount(string application, string applicationMode, string applicationModeExtended, string arrVersion, string browser, string browserMajorVersion, string clientVersion, string host, string pillar, string ring, string wacDatacenter, string wfeVersion, string dssVersion)
	{
		int num = 0;
		EventData* ptr = stackalloc EventData[13];
		checked
		{
			fixed (char* valuePtr = application)
			{
				fixed (char* valuePtr2 = applicationMode)
				{
					fixed (char* valuePtr3 = applicationModeExtended)
					{
						fixed (char* valuePtr4 = arrVersion)
						{
							fixed (char* valuePtr5 = browser)
							{
								fixed (char* valuePtr6 = browserMajorVersion)
								{
									fixed (char* valuePtr7 = clientVersion)
									{
										fixed (char* valuePtr8 = host)
										{
											fixed (char* valuePtr9 = pillar)
											{
												fixed (char* valuePtr10 = ring)
												{
													fixed (char* valuePtr11 = wacDatacenter)
													{
														fixed (char* valuePtr12 = wfeVersion)
														{
															fixed (char* valuePtr13 = dssVersion)
															{
																AddStringToData(ptr, num++, application, valuePtr);
																AddStringToData(ptr, num++, applicationMode, valuePtr2);
																AddStringToData(ptr, num++, applicationModeExtended, valuePtr3);
																AddStringToData(ptr, num++, arrVersion, valuePtr4);
																AddStringToData(ptr, num++, browser, valuePtr5);
																AddStringToData(ptr, num++, browserMajorVersion, valuePtr6);
																AddStringToData(ptr, num++, clientVersion, valuePtr7);
																AddStringToData(ptr, num++, host, valuePtr8);
																AddStringToData(ptr, num++, pillar, valuePtr9);
																AddStringToData(ptr, num++, ring, valuePtr10);
																AddStringToData(ptr, num++, wacDatacenter, valuePtr11);
																AddStringToData(ptr, num++, wfeVersion, valuePtr12);
																AddStringToData(ptr, num++, dssVersion, valuePtr13);
																Log.ShipAssertTag(37037785u, (LogCategory)913, num == 13, $"QoSSessionCount field count [Expected:{13}, Actual:{num}]");
																WriteEventCore(2, 13, ptr);
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	[Event(3, Version = 1, Level = EventLevel.Informational)]
	public unsafe void WriteQoSSessionFailure(string application, string applicationMode, string applicationModeExtended, string arrVersion, string browser, string browserMajorVersion, string clientVersion, string host, string pillar, string ring, string wacDatacenter, string wfeVersion, string causeIsInternalToWac, string dssVersion)
	{
		int num = 0;
		EventData* ptr = stackalloc EventData[14];
		checked
		{
			fixed (char* valuePtr = application)
			{
				fixed (char* valuePtr2 = applicationMode)
				{
					fixed (char* valuePtr3 = applicationModeExtended)
					{
						fixed (char* valuePtr4 = arrVersion)
						{
							fixed (char* valuePtr5 = browser)
							{
								fixed (char* valuePtr6 = browserMajorVersion)
								{
									fixed (char* valuePtr7 = clientVersion)
									{
										fixed (char* valuePtr8 = host)
										{
											fixed (char* valuePtr9 = pillar)
											{
												fixed (char* valuePtr10 = ring)
												{
													fixed (char* valuePtr11 = wacDatacenter)
													{
														fixed (char* valuePtr12 = wfeVersion)
														{
															fixed (char* valuePtr13 = causeIsInternalToWac)
															{
																fixed (char* valuePtr14 = dssVersion)
																{
																	AddStringToData(ptr, num++, application, valuePtr);
																	AddStringToData(ptr, num++, applicationMode, valuePtr2);
																	AddStringToData(ptr, num++, applicationModeExtended, valuePtr3);
																	AddStringToData(ptr, num++, arrVersion, valuePtr4);
																	AddStringToData(ptr, num++, browser, valuePtr5);
																	AddStringToData(ptr, num++, browserMajorVersion, valuePtr6);
																	AddStringToData(ptr, num++, clientVersion, valuePtr7);
																	AddStringToData(ptr, num++, host, valuePtr8);
																	AddStringToData(ptr, num++, pillar, valuePtr9);
																	AddStringToData(ptr, num++, ring, valuePtr10);
																	AddStringToData(ptr, num++, wacDatacenter, valuePtr11);
																	AddStringToData(ptr, num++, wfeVersion, valuePtr12);
																	AddStringToData(ptr, num++, causeIsInternalToWac, valuePtr13);
																	AddStringToData(ptr, num++, dssVersion, valuePtr14);
																	Log.ShipAssertTag(37037786u, (LogCategory)913, num == 14, $"QoSSessionFailure field count [Expected:{14}, Actual:{num}]");
																	WriteEventCore(3, 14, ptr);
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	[Event(4, Version = 1, Level = EventLevel.Informational)]
	public unsafe void WriteQoSEventIndividualFailure(string application, string applicationMode, string applicationModeExtended, string arrVersion, string browser, string browserMajorVersion, string clientVersion, string host, string pillar, string ring, string wacDatacenter, string wfeVersion, string errorId, string errorName, string impact, string causeIsInternalToWac, string includedInOverallFailureRateForAlerting, string dssVersion)
	{
		int num = 0;
		EventData* ptr = stackalloc EventData[18];
		checked
		{
			fixed (char* valuePtr = application)
			{
				fixed (char* valuePtr2 = applicationMode)
				{
					fixed (char* valuePtr3 = applicationModeExtended)
					{
						fixed (char* valuePtr4 = arrVersion)
						{
							fixed (char* valuePtr5 = browser)
							{
								fixed (char* valuePtr6 = browserMajorVersion)
								{
									fixed (char* valuePtr7 = clientVersion)
									{
										fixed (char* valuePtr8 = host)
										{
											fixed (char* valuePtr9 = pillar)
											{
												fixed (char* valuePtr10 = ring)
												{
													fixed (char* valuePtr11 = wacDatacenter)
													{
														fixed (char* valuePtr12 = wfeVersion)
														{
															fixed (char* valuePtr13 = errorId)
															{
																fixed (char* valuePtr14 = errorName)
																{
																	fixed (char* valuePtr15 = impact)
																	{
																		fixed (char* valuePtr16 = causeIsInternalToWac)
																		{
																			fixed (char* valuePtr17 = includedInOverallFailureRateForAlerting)
																			{
																				fixed (char* valuePtr18 = dssVersion)
																				{
																					AddStringToData(ptr, num++, application, valuePtr);
																					AddStringToData(ptr, num++, applicationMode, valuePtr2);
																					AddStringToData(ptr, num++, applicationModeExtended, valuePtr3);
																					AddStringToData(ptr, num++, arrVersion, valuePtr4);
																					AddStringToData(ptr, num++, browser, valuePtr5);
																					AddStringToData(ptr, num++, browserMajorVersion, valuePtr6);
																					AddStringToData(ptr, num++, clientVersion, valuePtr7);
																					AddStringToData(ptr, num++, host, valuePtr8);
																					AddStringToData(ptr, num++, pillar, valuePtr9);
																					AddStringToData(ptr, num++, ring, valuePtr10);
																					AddStringToData(ptr, num++, wacDatacenter, valuePtr11);
																					AddStringToData(ptr, num++, wfeVersion, valuePtr12);
																					AddStringToData(ptr, num++, errorId, valuePtr13);
																					AddStringToData(ptr, num++, errorName, valuePtr14);
																					AddStringToData(ptr, num++, impact, valuePtr15);
																					AddStringToData(ptr, num++, causeIsInternalToWac, valuePtr16);
																					AddStringToData(ptr, num++, includedInOverallFailureRateForAlerting, valuePtr17);
																					AddStringToData(ptr, num++, dssVersion, valuePtr18);
																					Log.ShipAssertTag(37037787u, (LogCategory)913, num == 18, $"QoSEventIndividualFailure field count [Expected:{18}, Actual:{num}]");
																					WriteEventCore(4, 18, ptr);
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	[NonEvent]
	private unsafe void AddStringToData(EventData* dataDesc, int i, string value, char* valuePtr)
	{
		((EventData*)((byte*)dataDesc + checked(unchecked((nint)i) * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)valuePtr;
		((EventData*)((byte*)dataDesc + checked(unchecked((nint)i) * unchecked((nint)sizeof(EventData)))))->Size = checked((value.Length + 1) * 2);
	}
}
