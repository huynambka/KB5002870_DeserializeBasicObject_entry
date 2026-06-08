using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public enum FaultCode
{
	[EnumMember]
	DataConnectivityError = 0,
	[EnumMember]
	DataSourceConnectionError = 1,
	[EnumMember]
	DataSourcePermissionError = 2,
	[EnumMember]
	EmptyRasterDiagramRequest = 3,
	[EnumMember]
	EmptyVectorDiagramRequest = 4,
	[EnumMember]
	OfficeDataConnectionFileNotFound = 5,
	[EnumMember]
	OfficeDataConnectionFileRetrievalError = 6,
	[EnumMember]
	OfficeDataConnectionFileAccessDenied = 7,
	[EnumMember]
	IncompatibleDomain = 8,
	[EnumMember]
	WssViewAccessDenied = 9,
	[EnumMember]
	WssListAccessDenied = 10,
	[EnumMember]
	InvalidPageNumber = 11,
	[EnumMember]
	InvalidResolution = 12,
	[EnumMember]
	InvalidFileUrl = 13,
	[EnumMember]
	RasterizationError = 14,
	[EnumMember]
	InvalidFileExtension = 15,
	[EnumMember]
	EmptyServerData = 16,
	[EnumMember]
	OpenServerFileFailed = 17,
	[EnumMember]
	NoReadPermissionToFile = 18,
	[EnumMember]
	KeyNotFoundFromCollection = 19,
	[EnumMember]
	ExceededMaxDiagramSize = 20,
	[EnumMember]
	IncompatibleVersion = 21,
	[EnumMember]
	DataProviderNotTrusted = 22,
	[EnumMember]
	DataBindingConflict = 23,
	[EnumMember]
	UnableToGetExternalDataSourceCredentials = 24,
	[EnumMember]
	UnattendedAccountTypeMismatch = 25,
	[EnumMember]
	RecalcTimedOut = 26,
	[EnumMember]
	LicenseExpired = 27,
	[EnumMember]
	InvalidZoomLevel = 100,
	[EnumMember]
	VSDXFileLoadGenericError = 101,
	[EnumMember]
	VSDXFileLoadPermissionError = 102,
	[EnumMember]
	VSDXFileSizeError = 103,
	[EnumMember]
	WebPartConfigError = 104,
	[EnumMember]
	EmptyRasterPageRequest = 105,
	[EnumMember]
	EmptyRasterPageItemRequest = 106,
	[EnumMember]
	VDWNotSupportExternalList = 107,
	[EnumMember]
	ExternalListConfigurationNotSupported = 108,
	[EnumMember]
	IncompatibleDomain_15 = 109,
	[EnumMember]
	FileNotLockedOnServer = 110,
	[EnumMember]
	FileAlreadyCheckedOutOnServer = 111,
	[EnumMember]
	FileAlreadyLockedOnServer = 112,
	[EnumMember]
	DocumentCheckoutRequired = 113,
	[EnumMember]
	ExcelFileNotInSharePoint = 114,
	[EnumMember]
	PageDrawingAreaSizeUnsupported = 115,
	[EnumMember]
	PageImageSizeUnsupported = 116,
	[EnumMember]
	PageFailToRaster = 117,
	[EnumMember]
	CannotRetrieveExternalListData = 118
}
