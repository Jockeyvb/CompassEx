using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CommLib.Dto;


/// <summary>
/// 接收的数据传输对象 (DTO) 示例
/// </summary>
public class MailEventDto
{
    /// <summary>
    /// 邮件事件类型
    /// </summary>
    public enum MailEventType
    {
        None = 0,
        /// <summary>
        /// 注册验证码
        /// </summary>
        [Description("注册验证码")]
        SendRegVerifCode = 1,
        /// <summary>
        /// 登录验证码
        /// </summary>
        [Description("密码验证码")]
        SendLoginVerifCode = 2,

        /// <summary>
        /// 注销帐号验证码
        /// </summary>
        [Description("注销帐号验证码")]
        SendDeleteAccountVerifCode = 4,

        /// <summary>
        /// 修改用户资料验证码
        /// </summary>
        [Description("修改用户资料验证码")]
        ChangePersonInfo = 8,

        /// <summary>
        /// 忘记密码
        /// </summary>
        [Description("忘记/重置密码")]
        ForgotOrReset = 16

    }

    /// <summary>
    /// 发送来源
    /// </summary>
    public string From { get; set; }

    /// <summary>
    /// 要发送的目标
    /// </summary>
    public List<string> To { get; set; }

    /// <summary>
    /// 事件类型
    /// </summary>
    public MailEventType EventType { get; set; }

    /// <summary>
    /// 用户帐号（或EMail地址） 帐号唯一
    /// </summary>
    public string Account { get; set; }



    /// <summary>
    /// 邮件主题
    /// </summary>
    public string Subject { get; set; }

    /// <summary>
    /// 邮件正文或其他扩展字段
    /// </summary>
    public string Content { get; set; }
}
