using System;
using System.Collections.Generic;
using System.Text;

namespace CommLib.Dto;


public enum CheckAccountType
{
    LoginName = 0,
    Tel = 1,
    EMail = 2
}


/// <summary>
/// 接收的数据传输对象 (DTO) 示例
/// </summary>
public class RegDto
{

    public string LoginName { get; set; }


    public string LoginPassword { get; set; }

    public string TrueName { get; set; }

    public string Tel { get; set; }
    public string EMail { get; set; }
    public string WeChat { get; set; }
    public string Sex { get; set; }

    public string EMailVerifCode { get; set; }



}
