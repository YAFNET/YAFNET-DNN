/* Yet Another Forum.NET
 * Copyright (C) 2003-2005 Bjørnar Henden
 * Copyright (C) 2006-2013 Jaben Cargman
 * Copyright (C) 2014-2026 Ingo Herbote
 * https://www.yetanotherforum.net/
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * See the NOTICE file distributed with this work for additional
 * information regarding copyright ownership.
 * You may obtain a copy of the License at
 *
 *     https://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

namespace YAF.DotNetNuke.Extensions;

/// <summary>
/// The asp net users extensions.
/// </summary>
public static class AspNetUsersExtensions
{
    /// <summary>
    /// Converts UserInfo to AspNetUsers
    /// </summary>
    /// <param name="userInfo">
    /// The user info.
    /// </param>
    /// <returns>
    /// The <see cref="AspNetUsers"/>, or null if there is no DNN user.
    /// </returns>
    public static AspNetUsers ToAspNetUsers(this UserInfo userInfo)
    {
        if (userInfo is null)
        {
            return null;
        }

        var user = new AspNetUsers
                       {
                           Id = userInfo.UserID.ToString(),
                           UserName = userInfo.Username,
                           Email = userInfo.Email,
                           IsApproved = !userInfo.IsDeleted,
                           CreateDate = userInfo.CreatedOnDate,
                           LastPasswordChangedDate = DateTime.Now,
                           LastLockoutDate = DateTime.MinValue.AddYears(1902),
                           FailedPasswordAnswerAttemptWindowStart = DateTime.MinValue.AddYears(1902),
                           FailedPasswordAttemptWindowStart = DateTime.MinValue.AddYears(1902),
                           Profile_Birthday = DateTime.MinValue.AddYears(1902)
                       };

        return user;
    }
}