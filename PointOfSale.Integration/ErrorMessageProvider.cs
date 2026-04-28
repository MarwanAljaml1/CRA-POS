namespace PointOfSale.Integration;

using Ideal.PointOfSale.Integration.Core.Helpers;
using System.Text.RegularExpressions;

public static class ErrorMessageProvider
{
    public static string GetMessage(ErrorCode code)
    {
        return code switch
        {
            ErrorCode.OK => "Transaction completed successfully.",
            ErrorCode.ERROR_INVALID_PARAMETER => "Invalid parameter provided.",
            ErrorCode.ERROR_TTO => "Transaction timed out.",
            ErrorCode.ERROR_TNL => "Terminal not logged on.",
            ErrorCode.ERROR_NPL => "No printer line available.",
            ErrorCode.ERROR_DCL => "Declined by card issuer.",
            ErrorCode.ERROR_PORT_CONNECTION => "Failed to connect to POS terminal port.",
            ErrorCode.ERROR_CTO => "Connection timed out.",
            ErrorCode.ERROR_SCP => "Secure communication problem.",
            ErrorCode.ERROR_TNF => "Transaction not found.",
            ErrorCode.ERROR_RTC => "Real-time clock error.",
            ErrorCode.ERROR_RTD => "Real-time data error.",
            ErrorCode.ERROR_NIF => "Network interface failure.",
            ErrorCode.ERROR_TXN_CANCELLED_BY_USER => "Transaction cancelled by user.",
            ErrorCode.ERROR_CARD_READ_FAIL => "Card read failed.",
            ErrorCode.ERROR_NOBATCH_AVAILABLE => "No batch available for settlement.",
            ErrorCode.ERROR_TXN_NOT_ENABLE => "Transaction type not enabled.",
            ErrorCode.ERROR_TIMEOUT_CARDENTRY => "Timeout while waiting for card entry.",
            ErrorCode.ERROR_TIMEOUT_PINENTRY => "Timeout while waiting for PIN entry.",
            ErrorCode.ERROR_TXN_DCCLINE_BY_HOST => "Transaction declined by host.",
            ErrorCode.ERROR_TXN_DCCLINE_BY_CARD => "Transaction declined by card.",
            ErrorCode.ERROR_TIMEOUT_DCCENTRY => "Timeout on DCC entry.",
            ErrorCode.ERROR_OUT_OF_PAPER => "Printer is out of paper.",
            ErrorCode.ERROR_TERMINAL_RESTARTED => "Terminal restarted unexpectedly.",
            ErrorCode.ERROR_TXN_APPROVED => "Transaction approved.",
            ErrorCode.ERROR_TXN_DECLINE => "Transaction declined.",
            ErrorCode.ERROR_TXN_WILL_REVERSED => "Transaction will be reversed.",
            ErrorCode.ERROR_TIME_TO_RESTART_TERMINAL => "Terminal needs to be restarted.",
            ErrorCode.ERROR_DEFUALT => "Default error occurred.",
            ErrorCode.ERROR_DLL_TIME_OUT => "POS integration DLL timed out.",
            _ => "Unknown error code."
        };
    }


    public static int GetMessage(string msg)
    {
        var match = Regex.Match(msg, @"code\s+(\d+)");
        int connectResult = match.Success ? int.Parse(match.Groups[1].Value) : -1;
        return connectResult;
    }
}
