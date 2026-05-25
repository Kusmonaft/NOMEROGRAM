using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    options.SerializerOptions.PropertyNamingPolicy = null;
});

var jwtKey = "SUPER_SECRET_KEY_FOR_NOMERROGRAM_2024_MIN_32_CHARS!!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();

var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "app.db");
Console.WriteLine($"📁 Путь к БД: {dbPath}");

// ==================== ФУНКЦИЯ ПОЛУЧЕНИЯ ФОТО ====================
string GetCarPhotoUrl(string brand, string model)
{
    var brandLower = brand.ToLower();
    var modelLower = model.ToLower();

    var photos = new Dictionary<string, string>
    {
        // Toyota
        {"toyota_camry", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/34/2018_Toyota_Camry_%28ASV70R%29_Ascent_sedan_%282018-08-27%29_01.jpg/640px-2018_Toyota_Camry_%28ASV70R%29_Ascent_sedan_%282018-08-27%29_01.jpg"},
        {"toyota_corolla", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f8/2019_Toyota_Corolla_%28ZRE211R%29_Ascent_sedan_%282019-01-04%29_01.jpg/640px-2019_Toyota_Corolla_%28ZRE211R%29_Ascent_sedan_%282019-01-04%29_01.jpg"},
        {"toyota_rav4", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6b/2019_Toyota_RAV4_%28AXAH52R%29_Cruiser_suv_%282019-01-04%29_01.jpg/640px-2019_Toyota_RAV4_%28AXAH52R%29_Cruiser_suv_%282019-01-04%29_01.jpg"},
        {"toyota_land cruiser", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1c/Toyota_Land_Cruiser_200_VX_V8_front_20100509.jpg/640px-Toyota_Land_Cruiser_200_VX_V8_front_20100509.jpg"},
        {"toyota_highlander", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0b/2020_Toyota_Highlander_XLE_AWD_%28US_market%29_front.jpg/640px-2020_Toyota_Highlander_XLE_AWD_%28US_market%29_front.jpg"},
        // Kia
        {"kia_rio", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2017_Kia_Rio_1.4_Front.jpg/640px-2017_Kia_Rio_1.4_Front.jpg"},
        {"kia_sportage", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2019_Kia_Sportage_1.6_GDi_ISG_2_%28UK_market%29_front.jpg/640px-2019_Kia_Sportage_1.6_GDi_ISG_2_%28UK_market%29_front.jpg"},
        {"kia_k5", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2021_Kia_K5_GT-Line_AWD_front.jpg/640px-2021_Kia_K5_GT-Line_AWD_front.jpg"},
        {"kia_sorento", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2020_Kia_Sorento_2.2_DiS_4_AWD_3_%28UK_market%29_front.jpg/640px-2020_Kia_Sorento_2.2_DiS_4_AWD_3_%28UK_market%29_front.jpg"},
        {"kia_cerato", "https://upload.wikimedia.org/wikipedia/commons/thumb/e/ea/2019_Kia_Cerato_S_Auto_2.0_Front.jpg/640px-2019_Kia_Cerato_S_Auto_2.0_Front.jpg"},
        // Hyundai
        {"hyundai_solaris", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2018_Hyundai_Solaris_1.6_Front.jpg/640px-2018_Hyundai_Solaris_1.6_Front.jpg"},
        {"hyundai_creta", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2020_Hyundai_Creta_1.6_Front.jpg/640px-2020_Hyundai_Creta_1.6_Front.jpg"},
        {"hyundai_tucson", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2019_Hyundai_Tucson_1.6_T-GDi_4WD_Premium_%28UK_market%29_front.jpg/640px-2019_Hyundai_Tucson_1.6_T-GDi_4WD_Premium_%28UK_market%29_front.jpg"},
        {"hyundai_santa fe", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Hyundai_Santa_Fe_2.2_CRDi_Premium_SE_4WD_5dr_DCT_%28UK_market%29_front.jpg/640px-2019_Hyundai_Santa_Fe_2.2_CRDi_Premium_SE_4WD_5dr_DCT_%28UK_market%29_front.jpg"},
        {"hyundai_sonata", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/52/2020_Hyundai_Sonata_2.5_SEL_%28US_market%29_front.jpg/640px-2020_Hyundai_Sonata_2.5_SEL_%28US_market%29_front.jpg"},
        // BMW
        {"bmw_3 series", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2019_BMW_3_Series_320i_M_Sport_Auto_2.0_Front.jpg/640px-2019_BMW_3_Series_320i_M_Sport_Auto_2.0_Front.jpg"},
        {"bmw_5 series", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_BMW_5_Series_520d_M_Sport_Auto_2.0_Front.jpg/640px-2017_BMW_5_Series_520d_M_Sport_Auto_2.0_Front.jpg"},
        {"bmw_x5", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2019_BMW_X5_xDrive30d_M_Sport_Auto_4WD_4dr_%28UK_market%29_front.jpg/640px-2019_BMW_X5_xDrive30d_M_Sport_Auto_4WD_4dr_%28UK_market%29_front.jpg"},
        {"bmw_x3", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2018_BMW_X3_xDrive20d_M_Sport_Auto_4WD_5dr_%28UK_market%29_front.jpg/640px-2018_BMW_X3_xDrive20d_M_Sport_Auto_4WD_5dr_%28UK_market%29_front.jpg"},
        {"bmw_x6", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/26/2020_BMW_X6_xDrive40i_M_Sport_Auto_4WD_4dr_%28UK_market%29_front.jpg/640px-2020_BMW_X6_xDrive40i_M_Sport_Auto_4WD_4dr_%28UK_market%29_front.jpg"},
        // Mercedes-Benz
        {"mercedes-benz_e-class", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2016_Mercedes-Benz_E-Class_E220d_AMG_Line_Premium_Auto_2.0_Front.jpg/640px-2016_Mercedes-Benz_E-Class_E220d_AMG_Line_Premium_Auto_2.0_Front.jpg"},
        {"mercedes-benz_c-class", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Mercedes-Benz_C-Class_C200_AMG_Line_Premium_Auto_1.5_Front.jpg/640px-2018_Mercedes-Benz_C-Class_C200_AMG_Line_Premium_Auto_1.5_Front.jpg"},
        {"mercedes-benz_gle", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2020_Mercedes-Benz_GLE_300d_4MATIC_AMG_Line_Premium_Auto_4MATIC_4dr_%28UK_market%29_front.jpg/640px-2020_Mercedes-Benz_GLE_300d_4MATIC_AMG_Line_Premium_Auto_4MATIC_4dr_%28UK_market%29_front.jpg"},
        {"mercedes-benz_glc", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2019_Mercedes-Benz_GLC_220d_4MATIC_AMG_Line_Premium_Auto_4MATIC_5dr_%28UK_market%29_front.jpg/640px-2019_Mercedes-Benz_GLC_220d_4MATIC_AMG_Line_Premium_Auto_4MATIC_5dr_%28UK_market%29_front.jpg"},
        {"mercedes-benz_s-class", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2014_Mercedes-Benz_S_500_L_4.7_Front.jpg/640px-2014_Mercedes-Benz_S_500_L_4.7_Front.jpg"},
        // Volkswagen
        {"volkswagen_polo", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2018_Volkswagen_Polo_1.0_TSI_R-Line_Style_%28UK_market%29_front.jpg/640px-2018_Volkswagen_Polo_1.0_TSI_R-Line_Style_%28UK_market%29_front.jpg"},
        {"volkswagen_tiguan", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2018_Volkswagen_Tiguan_2.0_TDI_4Motion_R-Line_Edition_%28UK_market%29_front.jpg/640px-2018_Volkswagen_Tiguan_2.0_TDI_4Motion_R-Line_Edition_%28UK_market%29_front.jpg"},
        {"volkswagen_passat", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2015_Volkswagen_Passat_2.0_TDI_BlueMotion_Technik_GT_%28UK_market%29_front.jpg/640px-2015_Volkswagen_Passat_2.0_TDI_BlueMotion_Technik_GT_%28UK_market%29_front.jpg"},
        {"volkswagen_touareg", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Volkswagen_Touareg_3.0_TDI_V6_4Motion_R-Line_Edition_%28UK_market%29_front.jpg/640px-2019_Volkswagen_Touareg_3.0_TDI_V6_4Motion_R-Line_Edition_%28UK_market%29_front.jpg"},
        {"volkswagen_golf", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2020_Volkswagen_Golf_Style_1.5_eTSI_%28UK_market%29_front.jpg/640px-2020_Volkswagen_Golf_Style_1.5_eTSI_%28UK_market%29_front.jpg"},
        // Audi
        {"audi_a4", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2016_Audi_A4_2.0_TDI_Ultra_S_Line_%28UK_market%29_front.jpg/640px-2016_Audi_A4_2.0_TDI_Ultra_S_Line_%28UK_market%29_front.jpg"},
        {"audi_a6", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2018_Audi_A6_40_TDI_quattro_S_Line_Edition_1_%28UK_market%29_front.jpg/640px-2018_Audi_A6_40_TDI_quattro_S_Line_Edition_1_%28UK_market%29_front.jpg"},
        {"audi_q5", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2017_Audi_Q5_2.0_TFSI_quattro_S_Line_%28UK_market%29_front.jpg/640px-2017_Audi_Q5_2.0_TFSI_quattro_S_Line_%28UK_market%29_front.jpg"},
        {"audi_q7", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2016_Audi_Q7_3.0_TDI_quattro_S_Line_%28UK_market%29_front.jpg/640px-2016_Audi_Q7_3.0_TDI_quattro_S_Line_%28UK_market%29_front.jpg"},
        {"audi_a3", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2013_Audi_A3_Sportback_1.4_TFSI_COD_Ambition_%28UK_market%29_front.jpg/640px-2013_Audi_A3_Sportback_1.4_TFSI_COD_Ambition_%28UK_market%29_front.jpg"},
        // Nissan
        {"nissan_qashqai", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2018_Nissan_Qashqai_1.3_DiG-T_N-Connecta_%28UK_market%29_front.jpg/640px-2018_Nissan_Qashqai_1.3_DiG-T_N-Connecta_%28UK_market%29_front.jpg"},
        {"nissan_x-trail", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Nissan_X-Trail_1.6_dCi_N-Connecta_%28UK_market%29_front.jpg/640px-2018_Nissan_X-Trail_1.6_dCi_N-Connecta_%28UK_market%29_front.jpg"},
        {"nissan_juke", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2020_Nissan_Juke_1.0_DiG-T_N-Connecta_%28UK_market%29_front.jpg/640px-2020_Nissan_Juke_1.0_DiG-T_N-Connecta_%28UK_market%29_front.jpg"},
        {"nissan_murano", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2016_Nissan_Murano_2.5_HEV_Tekna_%28UK_market%29_front.jpg/640px-2016_Nissan_Murano_2.5_HEV_Tekna_%28UK_market%29_front.jpg"},
        {"nissan_pathfinder", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_Nissan_Pathfinder_S_V6_%28US_market%29_front.jpg/640px-2017_Nissan_Pathfinder_S_V6_%28US_market%29_front.jpg"},
        // Mazda
        {"mazda_cx-5", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2018_Mazda_CX-5_2.0_Skyactiv-G_Nav_%28UK_market%29_front.jpg/640px-2018_Mazda_CX-5_2.0_Skyactiv-G_Nav_%28UK_market%29_front.jpg"},
        {"mazda_cx-9", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Mazda_CX-9_3.5_Skyactiv-G_Grand_Touring_%28US_market%29_front.jpg/640px-2017_Mazda_CX-9_3.5_Skyactiv-G_Grand_Touring_%28US_market%29_front.jpg"},
        {"mazda_6", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2018_Mazda_6_2.0_Skyactiv-G_Nav_%28UK_market%29_front.jpg/640px-2018_Mazda_6_2.0_Skyactiv-G_Nav_%28UK_market%29_front.jpg"},
        {"mazda_3", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Mazda_3_2.0_Skyactiv-G_Sport_%28UK_market%29_front.jpg/640px-2019_Mazda_3_2.0_Skyactiv-G_Sport_%28UK_market%29_front.jpg"},
        {"mazda_cx-30", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2020_Mazda_CX-30_G20_Touring_%28Australia%29_front.jpg/640px-2020_Mazda_CX-30_G20_Touring_%28Australia%29_front.jpg"},
        // Skoda
        {"skoda_octavia", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2020_Skoda_Octavia_1.5_TSI_SE_Technology_%28UK_market%29_front.jpg/640px-2020_Skoda_Octavia_1.5_TSI_SE_Technology_%28UK_market%29_front.jpg"},
        {"skoda_kodiaq", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Skoda_Kodiaq_2.0_TDI_SE_L_%28UK_market%29_front.jpg/640px-2017_Skoda_Kodiaq_2.0_TDI_SE_L_%28UK_market%29_front.jpg"},
        {"skoda_karoq", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2018_Skoda_Karoq_1.5_TSI_SE_Technology_%28UK_market%29_front.jpg/640px-2018_Skoda_Karoq_1.5_TSI_SE_Technology_%28UK_market%29_front.jpg"},
        {"skoda_rapid", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2017_Skoda_Rapid_1.4_TDI_SE_%28UK_market%29_front.jpg/640px-2017_Skoda_Rapid_1.4_TDI_SE_%28UK_market%29_front.jpg"},
        {"skoda_superb", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2016_Skoda_Superb_2.0_TDI_L%26K_%28UK_market%29_front.jpg/640px-2016_Skoda_Superb_2.0_TDI_L%26K_%28UK_market%29_front.jpg"},
        // Renault
        {"renault_duster", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2018_Renault_Duster_1.5_dCi_110_4x4_%28Russia%29_front.jpg/640px-2018_Renault_Duster_1.5_dCi_110_4x4_%28Russia%29_front.jpg"},
        {"renault_logan", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2017_Renault_Logan_1.6_%28Russia%29_front.jpg/640px-2017_Renault_Logan_1.6_%28Russia%29_front.jpg"},
        {"renault_sandero", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2020_Renault_Sandero_1.0_TCe_90_%28Russia%29_front.jpg/640px-2020_Renault_Sandero_1.0_TCe_90_%28Russia%29_front.jpg"},
        {"renault_kaptur", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2018_Renault_Kaptur_1.6_CVT_%28Russia%29_front.jpg/640px-2018_Renault_Kaptur_1.6_CVT_%28Russia%29_front.jpg"},
        {"renault_arkana", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2020_Renault_Arkana_1.6_CVT_%28Russia%29_front.jpg/640px-2020_Renault_Arkana_1.6_CVT_%28Russia%29_front.jpg"},
        // Lada
        {"lada_vesta", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2019_Lada_Vesta_1.6_%28Russia%29_front.jpg/640px-2019_Lada_Vesta_1.6_%28Russia%29_front.jpg"},
        {"lada_granta", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2018_Lada_Granta_1.6_%28Russia%29_front.jpg/640px-2018_Lada_Granta_1.6_%28Russia%29_front.jpg"},
        {"lada_xray", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2020_Lada_XRAY_1.8_%28Russia%29_front.jpg/640px-2020_Lada_XRAY_1.8_%28Russia%29_front.jpg"},
        {"lada_niva", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Lada_Niva_1.7_%28Russia%29_front.jpg/640px-2019_Lada_Niva_1.7_%28Russia%29_front.jpg"},
        {"lada_vesta sw cross", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2018_Lada_Vesta_SW_Cross_1.6_%28Russia%29_front.jpg/640px-2018_Lada_Vesta_SW_Cross_1.6_%28Russia%29_front.jpg"},
        // Lexus
        {"lexus_rx", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2016_Lexus_RX_450h_F_Sport_%28US_market%29_front.jpg/640px-2016_Lexus_RX_450h_F_Sport_%28US_market%29_front.jpg"},
        {"lexus_nx", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2018_Lexus_NX_300h_F_Sport_%28US_market%29_front.jpg/640px-2018_Lexus_NX_300h_F_Sport_%28US_market%29_front.jpg"},
        {"lexus_es", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2019_Lexus_ES_300h_F_Sport_%28US_market%29_front.jpg/640px-2019_Lexus_ES_300h_F_Sport_%28US_market%29_front.jpg"},
        {"lexus_gx", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2017_Lexus_GX_460_Premium_%28US_market%29_front.jpg/640px-2017_Lexus_GX_460_Premium_%28US_market%29_front.jpg"},
        {"lexus_lx", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2018_Lexus_LX_570_Supercharger_%28Russia%29_front.jpg/640px-2018_Lexus_LX_570_Supercharger_%28Russia%29_front.jpg"},
        // Infiniti
        {"infiniti_qx60", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_Infiniti_QX60_3.5_AWD_%28US_market%29_front.jpg/640px-2017_Infiniti_QX60_3.5_AWD_%28US_market%29_front.jpg"},
        {"infiniti_qx80", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Infiniti_QX80_5.6_AWD_%28US_market%29_front.jpg/640px-2018_Infiniti_QX80_5.6_AWD_%28US_market%29_front.jpg"},
        {"infiniti_q50", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Infiniti_Q50_3.0t_AWD_%28US_market%29_front.jpg/640px-2017_Infiniti_Q50_3.0t_AWD_%28US_market%29_front.jpg"},
        {"infiniti_qx50", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2019_Infiniti_QX50_2.0_AWD_%28US_market%29_front.jpg/640px-2019_Infiniti_QX50_2.0_AWD_%28US_market%29_front.jpg"},
        {"infiniti_q60", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_Infiniti_Q60_Red_Sport_400_%28US_market%29_front.jpg/640px-2017_Infiniti_Q60_Red_Sport_400_%28US_market%29_front.jpg"},
        // Mitsubishi
        {"mitsubishi_outlander", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2018_Mitsubishi_Outlander_2.4_PHEV_GS_%28UK_market%29_front.jpg/640px-2018_Mitsubishi_Outlander_2.4_PHEV_GS_%28UK_market%29_front.jpg"},
        {"mitsubishi_asx", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Mitsubishi_ASX_1.6_DiD_2_%28UK_market%29_front.jpg/640px-2017_Mitsubishi_ASX_1.6_DiD_2_%28UK_market%29_front.jpg"},
        {"mitsubishi_pajero", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2016_Mitsubishi_Pajero_3.2_DiD_%28Russia%29_front.jpg/640px-2016_Mitsubishi_Pajero_3.2_DiD_%28Russia%29_front.jpg"},
        {"mitsubishi_l200", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2017_Mitsubishi_L200_2.4_DiD_4Life_%28UK_market%29_front.jpg/640px-2017_Mitsubishi_L200_2.4_DiD_4Life_%28UK_market%29_front.jpg"},
        {"mitsubishi_eclipse cross", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2018_Mitsubishi_Eclipse_Cross_1.5_Turbo_%28UK_market%29_front.jpg/640px-2018_Mitsubishi_Eclipse_Cross_1.5_Turbo_%28UK_market%29_front.jpg"},
        // Suzuki
        {"suzuki_vitara", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2019_Suzuki_Vitara_1.4_BOOSTERJET_AllGrip_SZ-T_%28UK_market%29_front.jpg/640px-2019_Suzuki_Vitara_1.4_BOOSTERJET_AllGrip_SZ-T_%28UK_market%29_front.jpg"},
        {"suzuki_sx4", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Suzuki_SX4_S-Cross_1.6_DDiS_SZ-T_%28UK_market%29_front.jpg/640px-2017_Suzuki_SX4_S-Cross_1.6_DDiS_SZ-T_%28UK_market%29_front.jpg"},
        {"suzuki_swift", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2018_Suzuki_Swift_1.2_Dualjet_SZ-L_%28UK_market%29_front.jpg/640px-2018_Suzuki_Swift_1.2_Dualjet_SZ-L_%28UK_market%29_front.jpg"},
        {"suzuki_jimny", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2019_Suzuki_Jimny_1.5_SZ5_AllGrip_%28UK_market%29_front.jpg/640px-2019_Suzuki_Jimny_1.5_SZ5_AllGrip_%28UK_market%29_front.jpg"},
        {"suzuki_celerio", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2015_Suzuki_Celerio_1.0_Dualjet_SZ3_%28UK_market%29_front.jpg/640px-2015_Suzuki_Celerio_1.0_Dualjet_SZ3_%28UK_market%29_front.jpg"},
        // Volvo
        {"volvo_xc90", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2016_Volvo_XC90_D5_Inscription_AWD_%28UK_market%29_front.jpg/640px-2016_Volvo_XC90_D5_Inscription_AWD_%28UK_market%29_front.jpg"},
        {"volvo_xc60", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Volvo_XC60_D4_R-Design_AWD_%28UK_market%29_front.jpg/640px-2018_Volvo_XC60_D4_R-Design_AWD_%28UK_market%29_front.jpg"},
        {"volvo_s90", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Volvo_S90_D4_Inscription_AWD_%28UK_market%29_front.jpg/640px-2017_Volvo_S90_D4_Inscription_AWD_%28UK_market%29_front.jpg"},
        {"volvo_v60", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2019_Volvo_V60_D4_R-Design_AWD_%28UK_market%29_front.jpg/640px-2019_Volvo_V60_D4_R-Design_AWD_%28UK_market%29_front.jpg"},
        {"volvo_v90", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_Volvo_V90_D5_Inscription_AWD_%28UK_market%29_front.jpg/640px-2017_Volvo_V90_D5_Inscription_AWD_%28UK_market%29_front.jpg"},
        // Porsche
        {"porsche_cayenne", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2018_Porsche_Cayenne_S_E-Hybrid_%28UK_market%29_front.jpg/640px-2018_Porsche_Cayenne_S_E-Hybrid_%28UK_market%29_front.jpg"},
        {"porsche_macan", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Porsche_Macan_S_Diesel_%28UK_market%29_front.jpg/640px-2017_Porsche_Macan_S_Diesel_%28UK_market%29_front.jpg"},
        {"porsche_panamera", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2017_Porsche_Panamera_4S_E-Hybrid_%28UK_market%29_front.jpg/640px-2017_Porsche_Panamera_4S_E-Hybrid_%28UK_market%29_front.jpg"},
        {"porsche_911", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Porsche_911_Carrera_S_%28UK_market%29_front.jpg/640px-2019_Porsche_911_Carrera_S_%28UK_market%29_front.jpg"},
        {"porsche_taycan", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2020_Porsche_Taycan_4S_%28UK_market%29_front.jpg/640px-2020_Porsche_Taycan_4S_%28UK_market%29_front.jpg"},
        // Land Rover
        {"land rover_range rover", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2018_Land_Rover_Range_Rover_SDV8_Autobiography_%28UK_market%29_front.jpg/640px-2018_Land_Rover_Range_Rover_SDV8_Autobiography_%28UK_market%29_front.jpg"},
        {"land rover_discovery", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Land_Rover_Discovery_SDV6_HSE_%28UK_market%29_front.jpg/640px-2017_Land_Rover_Discovery_SDV6_HSE_%28UK_market%29_front.jpg"},
        {"land rover_defender", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2020_Land_Rover_Defender_110_D240_SE_%28UK_market%29_front.jpg/640px-2020_Land_Rover_Defender_110_D240_SE_%28UK_market%29_front.jpg"},
        {"land rover_range rover sport", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2018_Land_Rover_Range_Rover_Sport_SDV6_HSE_%28UK_market%29_front.jpg/640px-2018_Land_Rover_Range_Rover_Sport_SDV6_HSE_%28UK_market%29_front.jpg"},
        {"land rover_evoque", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2019_Land_Rover_Range_Rover_Evoque_D240_HSE_%28UK_market%29_front.jpg/640px-2019_Land_Rover_Range_Rover_Evoque_D240_HSE_%28UK_market%29_front.jpg"},
        // Jeep
        {"jeep_grand cherokee", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_Jeep_Grand_Cherokee_3.0_CRD_Overland_%28UK_market%29_front.jpg/640px-2017_Jeep_Grand_Cherokee_3.0_CRD_Overland_%28UK_market%29_front.jpg"},
        {"jeep_wrangler", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Jeep_Wrangler_2.2_Unlimited_Rubicon_%28US_market%29_front.jpg/640px-2018_Jeep_Wrangler_2.2_Unlimited_Rubicon_%28US_market%29_front.jpg"},
        {"jeep_compass", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2019_Jeep_Compass_1.4_MultiAir2_Limited_%28UK_market%29_front.jpg/640px-2019_Jeep_Compass_1.4_MultiAir2_Limited_%28UK_market%29_front.jpg"},
        {"jeep_renegade", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Jeep_Renegade_1.6_MultiJet_Limited_%28UK_market%29_front.jpg/640px-2017_Jeep_Renegade_1.6_MultiJet_Limited_%28UK_market%29_front.jpg"},
        {"jeep_gladiator", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2020_Jeep_Gladiator_Overland_%28US_market%29_front.jpg/640px-2020_Jeep_Gladiator_Overland_%28US_market%29_front.jpg"},
        // Cadillac
        {"cadillac_escalade", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2021_Cadillac_Escalade_Sport_%28US_market%29_front.jpg/640px-2021_Cadillac_Escalade_Sport_%28US_market%29_front.jpg"},
        {"cadillac_xt5", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2017_Cadillac_XT5_3.6_Premium_Luxury_%28US_market%29_front.jpg/640px-2017_Cadillac_XT5_3.6_Premium_Luxury_%28US_market%29_front.jpg"},
        {"cadillac_ct6", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2018_Cadillac_CT6_3.6_Premium_Luxury_%28US_market%29_front.jpg/640px-2018_Cadillac_CT6_3.6_Premium_Luxury_%28US_market%29_front.jpg"},
        {"cadillac_xt4", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2019_Cadillac_XT4_2.0_Sport_%28US_market%29_front.jpg/640px-2019_Cadillac_XT4_2.0_Sport_%28US_market%29_front.jpg"},
        {"cadillac_ct5", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2020_Cadillac_CT5_Sport_%28US_market%29_front.jpg/640px-2020_Cadillac_CT5_Sport_%28US_market%29_front.jpg"},
        // Dodge
        {"dodge_durango", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2018_Dodge_Durango_SRT_%28US_market%29_front.jpg/640px-2018_Dodge_Durango_SRT_%28US_market%29_front.jpg"},
        {"dodge_charger", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Dodge_Charger_SRT_Hellcat_%28US_market%29_front.jpg/640px-2017_Dodge_Charger_SRT_Hellcat_%28US_market%29_front.jpg"},
        {"dodge_challenger", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2019_Dodge_Challenger_SRT_Hellcat_Redeye_%28US_market%29_front.jpg/640px-2019_Dodge_Challenger_SRT_Hellcat_Redeye_%28US_market%29_front.jpg"},
        {"dodge_journey", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2017_Dodge_Journey_SXT_%28US_market%29_front.jpg/640px-2017_Dodge_Journey_SXT_%28US_market%29_front.jpg"},
        {"dodge_ram 1500", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2019_Ram_1500_Limited_%28US_market%29_front.jpg/640px-2019_Ram_1500_Limited_%28US_market%29_front.jpg"},
        // Chevrolet
        {"chevrolet_tahoe", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2021_Chevrolet_Tahoe_RST_%28US_market%29_front.jpg/640px-2021_Chevrolet_Tahoe_RST_%28US_market%29_front.jpg"},
        {"chevrolet_traverse", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2018_Chevrolet_Traverse_Premier_%28US_market%29_front.jpg/640px-2018_Chevrolet_Traverse_Premier_%28US_market%29_front.jpg"},
        {"chevrolet_equinox", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2019_Chevrolet_Equinox_Premier_%28US_market%29_front.jpg/640px-2019_Chevrolet_Equinox_Premier_%28US_market%29_front.jpg"},
        {"chevrolet_camaro", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2017_Chevrolet_Camaro_SS_%28US_market%29_front.jpg/640px-2017_Chevrolet_Camaro_SS_%28US_market%29_front.jpg"},
        {"chevrolet_silverado", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2019_Chevrolet_Silverado_1500_High_Country_%28US_market%29_front.jpg/640px-2019_Chevrolet_Silverado_1500_High_Country_%28US_market%29_front.jpg"},
        // Ford
        {"ford_explorer", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/2020_Ford_Explorer_ST_%28US_market%29_front.jpg/640px-2020_Ford_Explorer_ST_%28US_market%29_front.jpg"},
        {"ford_escape", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2018_Ford_Escape_Titanium_%28US_market%29_front.jpg/640px-2018_Ford_Escape_Titanium_%28US_market%29_front.jpg"},
        {"ford_f-150", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2021_Ford_F-150_Limited_%28US_market%29_front.jpg/640px-2021_Ford_F-150_Limited_%28US_market%29_front.jpg"},
        {"ford_mustang", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8f/2018_Ford_Mustang_GT_Premium_%28US_market%29_front.jpg/640px-2018_Ford_Mustang_GT_Premium_%28US_market%29_front.jpg"},
        {"ford_bronco", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2021_Ford_Bronco_Badlands_%28US_market%29_front.jpg/640px-2021_Ford_Bronco_Badlands_%28US_market%29_front.jpg"},
        // GMC
        {"gmc_yukon", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2021_GMC_Yukon_Denali_%28US_market%29_front.jpg/640px-2021_GMC_Yukon_Denali_%28US_market%29_front.jpg"},
        {"gmc_acadia", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2018_GMC_Acadia_Denali_%28US_market%29_front.jpg/640px-2018_GMC_Acadia_Denali_%28US_market%29_front.jpg"},
        {"gmc_terrain", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9e/2019_GMC_Terrain_Denali_%28US_market%29_front.jpg/640px-2019_GMC_Terrain_Denali_%28US_market%29_front.jpg"},
        {"gmc_sierra", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5f/2017_GMC_Sierra_1500_Denali_%28US_market%29_front.jpg/640px-2017_GMC_Sierra_1500_Denali_%28US_market%29_front.jpg"},
        {"gmc_canyon", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2017_GMC_Canyon_SLE_%28US_market%29_front.jpg/640px-2017_GMC_Canyon_SLE_%28US_market%29_front.jpg"},
        // Honda
        {"honda_cr-v", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6d/2018_Honda_CR-V_Touring_%28US_market%29_front.jpg/640px-2018_Honda_CR-V_Touring_%28US_market%29_front.jpg"},
        {"honda_pilot", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/2017_Honda_Pilot_Elite_%28US_market%29_front.jpg/640px-2017_Honda_Pilot_Elite_%28US_market%29_front.jpg"},
        {"honda_civic", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9f/2019_Honda_Civic_Type_R_%28US_market%29_front.jpg/640px-2019_Honda_Civic_Type_R_%28US_market%29_front.jpg"},
        {"honda_accord", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3f/2018_Honda_Accord_Touring_2.0T_%28US_market%29_front.jpg/640px-2018_Honda_Accord_Touring_2.0T_%28US_market%29_front.jpg"},
        {"honda_hr-v", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7f/2016_Honda_HR-V_EX-L_%28US_market%29_front.jpg/640px-2016_Honda_HR-V_EX-L_%28US_market%29_front.jpg"}
    };

    string key = $"{brandLower}_{modelLower}";
    if (photos.ContainsKey(key))
        return photos[key];

    var brandMatch = photos.FirstOrDefault(p => p.Key.StartsWith(brandLower));
    if (brandMatch.Key != null)
        return brandMatch.Value;

    return $"https://source.unsplash.com/640x360/?{Uri.EscapeDataString(brand)}+{Uri.EscapeDataString(model)}+car";
}

// ==================== ФУНКЦИЯ СОВЕТА ====================
string GetAdvice(List<string> restrictions, List<string> accidents, string mileageTrust)
{
    if (restrictions.Contains("арест"))
        return "🚫 НАЛОЖЕН АРЕСТ! НЕ ПОКУПАЙТЕ!";
    if (restrictions.Contains("залог"))
        return "⚠️ ЕСТЬ ЗАЛОГ! ПРОВЕРЬТЕ У НОТАРИУСА!";
    if (mileageTrust == "скручен")
        return "📉 ПРОБЕГ СКРУЧЕН! БУДЬТЕ ВНИМАТЕЛЬНЫ!";
    if (accidents.Count > 0)
        return "🛠️ БЫЛО ДТП! НУЖНА ДИАГНОСТИКА!";
    return "✅ История чистая, можно брать";
}

// ==================== ФУНКЦИЯ ТРАНСЛИТЕРАЦИИ ====================
string TransliterateToRussian(string plate)
{
    if (string.IsNullOrEmpty(plate)) return plate;
    var map = new Dictionary<char, char>
    {
        {'A', 'А'}, {'B', 'В'}, {'C', 'С'}, {'E', 'Е'}, {'H', 'Н'},
        {'K', 'К'}, {'M', 'М'}, {'O', 'О'}, {'P', 'Р'}, {'T', 'Т'},
        {'X', 'Х'}, {'Y', 'У'}
    };
    var result = new StringBuilder();
    foreach (char c in plate.ToUpper())
    {
        if (map.ContainsKey(c)) result.Append(map[c]);
        else if (c >= 'А' && c <= 'Я') result.Append(c);
        else result.Append(c);
    }
    return result.ToString();
}

// ==================== ХЕШИРОВАНИЕ ПАРОЛЯ ====================
string HashPassword(string password)
{
    using var sha256 = SHA256.Create();
    return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
}

// ==================== JWT ТОКЕН ====================
string GenerateJwtToken(int userId, string email, string fullName)
{
    var key = Encoding.UTF8.GetBytes(jwtKey);
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
        new Claim(ClaimTypes.Email, email),
        new Claim(ClaimTypes.Name, fullName ?? email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };
    var token = new JwtSecurityToken(
        expires: DateTime.UtcNow.AddHours(24),
        claims: claims,
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
    );
    return new JwtSecurityTokenHandler().WriteToken(token);
}

// ==================== ИНИЦИАЛИЗАЦИЯ БД ====================
void InitDatabase()
{
    try
    {
        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();
        Console.WriteLine("✅ Подключение к БД установлено");

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Email TEXT UNIQUE NOT NULL,
            PasswordHash TEXT NOT NULL,
            CreatedAt TEXT NOT NULL)";
        cmd.ExecuteNonQuery();
        Console.WriteLine("✅ Таблица Users создана");

        cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Cars (
            Plate TEXT PRIMARY KEY,
            Brand TEXT NOT NULL,
            Model TEXT,
            Year INTEGER NOT NULL,
            Owners INTEGER NOT NULL,
            Restrictions TEXT NOT NULL,
            Accidents TEXT NOT NULL,
            MileageTrust TEXT NOT NULL,
            LastCheckDate TEXT NOT NULL,
            PhotoUrl TEXT)";
        cmd.ExecuteNonQuery();
        Console.WriteLine("✅ Таблица Cars создана");

        // Проверка колонок
        cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA table_info(Cars)";
        var existingColumns = new List<string>();
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read()) existingColumns.Add(reader.GetString(1));
        }
        if (!existingColumns.Contains("Model"))
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "ALTER TABLE Cars ADD COLUMN Model TEXT";
            cmd.ExecuteNonQuery();
            Console.WriteLine("✅ Добавлена колонка Model");
        }
        if (!existingColumns.Contains("PhotoUrl"))
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "ALTER TABLE Cars ADD COLUMN PhotoUrl TEXT";
            cmd.ExecuteNonQuery();
            Console.WriteLine("✅ Добавлена колонка PhotoUrl");
        }

        // Счётчик
        cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Cars";
        int carCount = Convert.ToInt32(cmd.ExecuteScalar());
        Console.WriteLine($"📊 Машин в БД: {carCount}");

        if (carCount < 300)
        {
            Console.WriteLine("🔄 Генерация 300 автомобилей...");
            var brands = new[] { "Toyota", "Kia", "Hyundai", "BMW", "Mercedes-Benz", "Volkswagen", "Audi", "Nissan", "Mazda", "Skoda", "Renault", "Lada", "Lexus", "Volvo", "Porsche", "Land Rover", "Ford", "Honda", "Subaru", "Mitsubishi", "Suzuki", "Jeep", "Chevrolet", "Opel", "Peugeot", "Citroen", "Fiat", "Mini", "Jaguar", "Tesla", "Acura", "Infiniti" };
            var models = new[] { "Camry", "Corolla", "RAV4", "Rio", "Sportage", "Solaris", "Creta", "3 Series", "5 Series", "X5", "C-Class", "E-Class", "GLE", "Polo", "Tiguan", "Passat", "A4", "A6", "Q5", "Qashqai", "X-Trail", "CX-5", "Octavia", "Kodiaq", "Duster", "Logan", "Vesta", "Granta", "RX", "XC90", "Cayenne", "Range Rover", "Explorer", "Mustang", "Civic", "Accord", "Outback", "Outlander", "Vitara", "Grand Cherokee", "Malibu", "Astra", "308", "C4", "500", "Cooper", "F-Type", "Model 3", "Model Y", "MDX", "QX60", "Navigator", "Escalade", "Sierra" };
            string[] mileageTrust = { "честный", "скручен" };
            string[] restrictionTypes = { "[]", "[\"залог\"]", "[\"арест\"]", "[\"залог\",\"арест\"]" };
            string[] accidentTypes = { "[]", "[\"ДТП 2021\"]", "[\"ДТП 2020\"]", "[\"ДТП 2019\"]", "[\"ДТП 2022\"]" };
            Random rnd = new Random();
            string letters = "АВЕКМНОРСТУХ";
            var insertCmd = conn.CreateCommand();
            insertCmd.CommandText = @"INSERT OR REPLACE INTO Cars (Plate, Brand, Model, Year, Owners, Restrictions, Accidents, MileageTrust, LastCheckDate, PhotoUrl) VALUES (@Plate, @Brand, @Model, @Year, @Owners, @Restrictions, @Accidents, @MileageTrust, @LastCheckDate, @PhotoUrl)";

            for (int i = 0; i < 300; i++)
            {
                string brand = brands[rnd.Next(brands.Length)];
                string model = models[rnd.Next(models.Length)];
                int year = rnd.Next(2010, 2026);
                int owners = rnd.Next(1, 5);
                string restrictions = restrictionTypes[rnd.Next(restrictionTypes.Length)];
                string accidents = accidentTypes[rnd.Next(accidentTypes.Length)];
                string mileage = mileageTrust[rnd.Next(mileageTrust.Length)];
                string lastCheck = $"{rnd.Next(2023, 2026)}-{rnd.Next(1, 13):D2}-{rnd.Next(1, 29):D2}";
                char l1 = letters[rnd.Next(letters.Length)];
                char l2 = letters[rnd.Next(letters.Length)];
                char l3 = letters[rnd.Next(letters.Length)];
                int num = rnd.Next(100, 1000);
                int region = rnd.Next(1, 178);
                string plate = $"{l1}{num:D3}{l2}{l3}{region:D2}";
                string photoUrl = GetCarPhotoUrl(brand, model);

                insertCmd.Parameters.Clear();
                insertCmd.Parameters.AddWithValue("@Plate", plate);
                insertCmd.Parameters.AddWithValue("@Brand", brand);
                insertCmd.Parameters.AddWithValue("@Model", model);
                insertCmd.Parameters.AddWithValue("@Year", year);
                insertCmd.Parameters.AddWithValue("@Owners", owners);
                insertCmd.Parameters.AddWithValue("@Restrictions", restrictions);
                insertCmd.Parameters.AddWithValue("@Accidents", accidents);
                insertCmd.Parameters.AddWithValue("@MileageTrust", mileage);
                insertCmd.Parameters.AddWithValue("@LastCheckDate", lastCheck);
                insertCmd.Parameters.AddWithValue("@PhotoUrl", photoUrl);
                insertCmd.ExecuteNonQuery();

                if ((i + 1) % 50 == 0) Console.WriteLine($"   Добавлено {i + 1} автомобилей");
            }
            Console.WriteLine("✅ 300 автомобилей добавлено");
        }

        // Тестовый пользователь
        cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Users";
        int userCount = Convert.ToInt32(cmd.ExecuteScalar());
        if (userCount == 0)
        {
            var insertUser = conn.CreateCommand();
            insertUser.CommandText = @"INSERT INTO Users (FullName, Email, PasswordHash, CreatedAt) VALUES (@FullName, @Email, @PasswordHash, @CreatedAt)";
            insertUser.Parameters.AddWithValue("@FullName", "TEST USER");
            insertUser.Parameters.AddWithValue("@Email", "test@test.com");
            insertUser.Parameters.AddWithValue("@PasswordHash", HashPassword("123456"));
            insertUser.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("O"));
            insertUser.ExecuteNonQuery();
            Console.WriteLine("✅ Тестовый пользователь: test@test.com / 123456");
        }

        // Примеры номеров
        cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Plate FROM Cars LIMIT 10";
        Console.WriteLine("📋 Примеры номеров:");
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read()) Console.WriteLine($"   {reader.GetString(0)}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ОШИБКА БД: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
    }
}

InitDatabase();

// ==================== API ENDPOINTS ====================

app.MapGet("/api", () => Results.Json(new
{
    message = "🚗 Номерограм API v3.0",
    status = "running",
    endpoints = new[] { "/api/auth/register (POST)", "/api/auth/login (POST)", "/api/cars/stats (GET)", "/api/cars/check/{plate} (GET)", "/api/debug/plates (GET)" }
}));

app.MapPost("/api/auth/register", async (HttpContext ctx) =>
{
    try
    {
        using var reader = new StreamReader(ctx.Request.Body);
        var body = await reader.ReadToEndAsync();
        var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        string fullName = root.GetProperty("fullName").GetString()?.Trim().ToUpper();
        string email = root.GetProperty("email").GetString()?.Trim().ToLower();
        string password = root.GetProperty("password").GetString();

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Results.BadRequest(new { message = "ЗАПОЛНИТЕ ВСЕ ПОЛЯ" });
        if (password.Length < 4)
            return Results.BadRequest(new { message = "ПАРОЛЬ МИНИМУМ 4 СИМВОЛА" });

        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();

        var checkCmd = conn.CreateCommand();
        checkCmd.CommandText = "SELECT Id FROM Users WHERE Email = @Email";
        checkCmd.Parameters.AddWithValue("@Email", email);
        if (checkCmd.ExecuteScalar() != null)
            return Results.Conflict(new { message = "EMAIL УЖЕ ЗАНЯТ" });

        var insertCmd = conn.CreateCommand();
        insertCmd.CommandText = @"INSERT INTO Users (FullName, Email, PasswordHash, CreatedAt) VALUES (@FullName, @Email, @PasswordHash, @CreatedAt); SELECT last_insert_rowid();";
        insertCmd.Parameters.AddWithValue("@FullName", fullName);
        insertCmd.Parameters.AddWithValue("@Email", email);
        insertCmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
        insertCmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("O"));

        int userId = Convert.ToInt32(insertCmd.ExecuteScalar());
        string token = GenerateJwtToken(userId, email, fullName);

        return Results.Ok(new { token = token, userId = userId, email = email, fullName = fullName, message = "РЕГИСТРАЦИЯ УСПЕШНА" });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка регистрации: {ex.Message}");
        return Results.Json(new { message = $"ОШИБКА: {ex.Message}" }, statusCode: 500);
    }
});

app.MapPost("/api/auth/login", async (HttpContext ctx) =>
{
    try
    {
        using var reader = new StreamReader(ctx.Request.Body);
        var body = await reader.ReadToEndAsync();
        var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        string email = root.GetProperty("email").GetString()?.Trim().ToLower();
        string password = root.GetProperty("password").GetString();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Results.BadRequest(new { message = "ВВЕДИТЕ EMAIL И ПАРОЛЬ" });

        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, FullName, PasswordHash FROM Users WHERE Email = @Email";
        cmd.Parameters.AddWithValue("@Email", email);

        using var reader2 = await cmd.ExecuteReaderAsync();
        if (!reader2.Read())
            return Results.Json(new { message = "НЕВЕРНЫЙ EMAIL ИЛИ ПАРОЛЬ" }, statusCode: 401);

        string storedHash = reader2.GetString(2);
        if (storedHash != HashPassword(password))
            return Results.Json(new { message = "НЕВЕРНЫЙ EMAIL ИЛИ ПАРОЛЬ" }, statusCode: 401);

        int userId = reader2.GetInt32(0);
        string fullName = reader2.GetString(1);
        string token = GenerateJwtToken(userId, email, fullName);

        return Results.Ok(new { token = token, userId = userId, email = email, fullName = fullName, message = "ДОБРО ПОЖАЛОВАТЬ!" });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка логина: {ex.Message}");
        return Results.Json(new { message = $"ОШИБКА: {ex.Message}" }, statusCode: 500);
    }
});

app.MapGet("/api/cars/stats", async (HttpContext ctx) =>
{
    if (!ctx.User.Identity?.IsAuthenticated ?? true)
        return Results.Json(new { message = "ТРЕБУЕТСЯ АВТОРИЗАЦИЯ" }, statusCode: 401);

    try
    {
        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Cars";
        int total = Convert.ToInt32(cmd.ExecuteScalar());

        cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Cars WHERE MileageTrust = 'скручен'";
        int rolled = Convert.ToInt32(cmd.ExecuteScalar());

        cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Cars WHERE Restrictions != '[]'";
        int restricted = Convert.ToInt32(cmd.ExecuteScalar());

        return Results.Ok(new { total, rolled, restricted });
    }
    catch (Exception ex)
    {
        return Results.Json(new { message = ex.Message }, statusCode: 500);
    }
});

app.MapGet("/api/cars/check/{plate}", async (string plate, HttpContext ctx) =>
{
    if (!ctx.User.Identity?.IsAuthenticated ?? true)
        return Results.Json(new { message = "ТРЕБУЕТСЯ АВТОРИЗАЦИЯ" }, statusCode: 401);

    try
    {
        string originalPlate = plate.Trim().ToUpper();
        string searchPlate = TransliterateToRussian(originalPlate);

        Console.WriteLine($"🔍 Поиск: '{originalPlate}' -> '{searchPlate}'");

        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Cars WHERE Plate = @Plate";
        cmd.Parameters.AddWithValue("@Plate", searchPlate);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!reader.Read())
        {
            Console.WriteLine($"❌ Номер {searchPlate} не найден");
            return Results.Ok(new { found = false, message = "АВТОМОБИЛЬ НЕ НАЙДЕН" });
        }

        var restrictions = JsonSerializer.Deserialize<List<string>>(reader.GetString(5)) ?? new List<string>();
        var accidents = JsonSerializer.Deserialize<List<string>>(reader.GetString(6)) ?? new List<string>();

        Console.WriteLine($"✅ Найден: {reader.GetString(0)} | {reader.GetString(1)} {reader.GetString(2)}");

        return Results.Ok(new
        {
            found = true,
            plate = reader.GetString(0),
            brand = reader.GetString(1),
            model = reader.GetString(2) ?? "",
            year = reader.GetInt32(3),
            owners = reader.GetInt32(4),
            restrictions = restrictions,
            accidents = accidents,
            mileageTrust = reader.GetString(7),
            advice = GetAdvice(restrictions, accidents, reader.GetString(7)),
            lastCheckDate = reader.GetString(8),
            photoUrl = reader.GetString(9) ?? ""
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка поиска: {ex.Message}");
        return Results.Json(new { message = ex.Message }, statusCode: 500);
    }
});

app.MapGet("/api/debug/plates", (HttpContext ctx) =>
{
    try
    {
        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Plate FROM Cars LIMIT 20";
        var plates = new List<string>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) plates.Add(reader.GetString(0));
        return Results.Ok(new { plates = plates, total = plates.Count });
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

app.MapPost("/api/admin/update-photos", async (HttpContext ctx) =>
{
    using var conn = new SqliteConnection($"Data Source={dbPath}");
    conn.Open();
    var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT Plate, Brand, Model FROM Cars";
    int updated = 0;
    using var reader = await cmd.ExecuteReaderAsync();
    while (reader.Read())
    {
        string plate = reader.GetString(0);
        string brand = reader.GetString(1);
        string model = reader.GetString(2);
        string newPhotoUrl = GetCarPhotoUrl(brand, model);
        var updateCmd = conn.CreateCommand();
        updateCmd.CommandText = "UPDATE Cars SET PhotoUrl = @PhotoUrl WHERE Plate = @Plate";
        updateCmd.Parameters.AddWithValue("@PhotoUrl", newPhotoUrl);
        updateCmd.Parameters.AddWithValue("@Plate", plate);
        updateCmd.ExecuteNonQuery();
        updated++;
    }
    return Results.Ok(new { message = $"Обновлено фото для {updated} автомобилей" });
});

Console.WriteLine("=========================================");
Console.WriteLine("🚗 Сервер запущен!");
Console.WriteLine("📍 http://localhost:5283");
Console.WriteLine("🔍 Проверка: http://localhost:5283/api/debug/plates");
Console.WriteLine("👤 Тест: test@test.com / 123456");
Console.WriteLine("=========================================");

app.Run("http://localhost:5283");