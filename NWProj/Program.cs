var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//-------------------------------------------------------------------
// Habilita o serviço de AUTENTICAÇÃO para COOKIE
//-------------------------------------------------------------------
builder.Services.AddAuthentication("CookieAuntenticacao").AddCookie("CookieAuntenticacao",
                                               options =>
                                               {
                                                   options.Cookie.Name = "CookieAuntenticacao";
                                                   options.ExpireTimeSpan = TimeSpan.FromMinutes(100);
                                                   options.LoginPath = "/Credencial/LoginExibir";
                                                   options.AccessDeniedPath = "/Credencial/AcessoNegado";
                                               });


//-------------------------------------------------------------------
// Habilita o serviço de AUTORIZAÇÃO para COOKIE
// Cria POLÍTICAS de acesso
//-------------------------------------------------------------------
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PermUsuGeral",
                      policy => policy.RequireClaim("Permissao", "USU"));
    options.AddPolicy("PermUsuAdm",
                      policy => policy.RequireClaim("Permissao", "ADM"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

//-------------------------------------------------------------------
// Transforma o Cookie de Autenticação em Contexto de Segurança
//-------------------------------------------------------------------
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AreaPublica}/{action=IndexPublico}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AreaAdministrativa}/{action=IndexAdministrativo}");

app.Run();
