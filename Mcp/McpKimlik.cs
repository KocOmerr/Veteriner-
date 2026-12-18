using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Text;
using System.Security.Claims;
using VeterinerUygulamasi.Models;
namespace VeterinerUygulamasi.Mcp;
public class McpKimlik(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder,UserManager<Kullanici> yonetici,SignInManager<Kullanici> giris):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder){
 protected override async Task<AuthenticateResult> HandleAuthenticateAsync(){var baslik=Request.Headers.Authorization.ToString();if(!baslik.StartsWith("Basic ",StringComparison.OrdinalIgnoreCase))return AuthenticateResult.NoResult();try{var veri=Encoding.UTF8.GetString(Convert.FromBase64String(baslik[6..])).Split(':',2);if(veri.Length!=2)return AuthenticateResult.Fail("Geçersiz kimlik");var k=await yonetici.FindByEmailAsync(veri[0]);if(k==null||!(await giris.CheckPasswordSignInAsync(k,veri[1],true)).Succeeded||!await yonetici.IsInRoleAsync(k,"Uye"))return AuthenticateResult.Fail("Geçersiz kimlik");var principal=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,k.Id),new Claim(ClaimTypes.Name,k.UserName!),new Claim(ClaimTypes.Role,"Uye")},Scheme.Name));return AuthenticateResult.Success(new AuthenticationTicket(principal,Scheme.Name));}catch(FormatException){return AuthenticateResult.Fail("Geçersiz kimlik");}}
}