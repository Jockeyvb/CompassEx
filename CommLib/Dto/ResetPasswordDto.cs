using System;
using System.Collections.Generic;
using System.Text;

namespace CommLib.Dto;

public class ResetPasswordDto
{
    /// <summary>
    /// 可以为登录名称或EMail地址
    /// </summary>
    public string Account { get; set; } = "";


    public string LoginName { get; set; } = "";
    public string EMail { get; set; } = "";
    public bool IsFinished { get; set; } = false;

    public string EMailVerifCode { get; set; } = "";
    public string LoginPassword { get; set; } = "";
    public string RePassword { get; set; } = "";


    public string TelVerifCode { get; set; } = "";
}
