using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class RenameUserItemsSprites
{
    private static readonly Dictionary<string, string> RenameMap = new Dictionary<string, string>
    {
        { "user_items_spritesheet_0", "flycam_mini" },
        { "user_items_spritesheet_1", "day_den_nhay" },
        { "user_items_spritesheet_2", "xien_keo_nuong" },
        { "user_items_spritesheet_3", "bo_cau_ca" },
        { "user_items_spritesheet_4", "bao_vot_cau_long" },
        { "user_items_spritesheet_5", "can_cau" },
        { "user_items_spritesheet_6", "day_thung" },

        { "user_items_spritesheet_7", "goi_chu_u" },
        { "user_items_spritesheet_8", "ong_tho_lan" },
        { "user_items_spritesheet_9", "vot_cau_long" },
        { "user_items_spritesheet_10", "khoa_chu_u" },
        { "user_items_spritesheet_11", "o_cam_dien_dai" },

        { "user_items_spritesheet_12", "noi_cam_trai" },
        { "user_items_spritesheet_13", "noi_sup_ca" },
        { "user_items_spritesheet_14", "bo_ngu_du_lich" },
        { "user_items_spritesheet_15", "bo_flycam_gap_gon" },
        { "user_items_spritesheet_16", "bo_lan_bien" },
        { "user_items_spritesheet_17", "thuoc_e_ke" },
        { "user_items_spritesheet_18", "gau_bong_nho" },
        { "user_items_spritesheet_19", "den_ngu_cam_dien_1" },
        { "user_items_spritesheet_20", "den_ngu_cam_dien_2" },

        { "user_items_spritesheet_21", "cuon_day_leo" },
        { "user_items_spritesheet_22", "hat_ngu_coc" },
        { "user_items_spritesheet_23", "que_dan" },
        { "user_items_spritesheet_24", "ban_chai" },
        { "user_items_spritesheet_25", "den_ngu" },
        { "user_items_spritesheet_26", "bat_ngu_coc_sua" },
        { "user_items_spritesheet_27", "khan_len_dan_do" },
        { "user_items_spritesheet_28", "coc_danh_rang" },
        { "user_items_spritesheet_29", "van_truot" },
        { "user_items_spritesheet_30", "bep_mini" },

        { "user_items_spritesheet_31", "ca_tuoi" },
        { "user_items_spritesheet_32", "bep_da_ngoai" },
        { "user_items_spritesheet_33", "tay_dieu_khien" },
        { "user_items_spritesheet_34", "kinh_lan" },
        { "user_items_spritesheet_35", "keo_deo" },
        { "user_items_spritesheet_36", "hop_moi_cau" },
        { "user_items_spritesheet_37", "binh_gas_nho" },
        { "user_items_spritesheet_38", "moc_leo_nui" },
        { "user_items_spritesheet_39", "bang_gac" },
        { "user_items_spritesheet_40", "lo_sat_trung" },
        { "user_items_spritesheet_41", "tui_so_cuu" },

        { "user_items_spritesheet_42", "bit_mat_ngu" },
        { "user_items_spritesheet_43", "qua_cau_long" },
        { "user_items_spritesheet_44", "cuc_rubik" },
        { "user_items_spritesheet_45", "dong_ho" },
        { "user_items_spritesheet_46", "banh_mi_goi" },
        { "user_items_spritesheet_47", "hu_mut_dau" },
        { "user_items_spritesheet_48", "hop_sua_dac" },
        { "user_items_spritesheet_49", "cuon_len" },
        { "user_items_spritesheet_50", "kem_danh_rang" },
        { "user_items_spritesheet_51", "so_bo_tui" },
        { "user_items_spritesheet_52", "but_may" },
        { "user_items_spritesheet_53", "banh_mi_mut_dau" },
        { "user_items_spritesheet_54", "so_tay_gai_but" }
    };

    public static string Execute()
    {
        const string assetPath = "Assets/UI/user_items_spritesheet.png";
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            return "ERROR: TextureImporter not found at " + assetPath;
        }

#pragma warning disable CS0618
        var sheet = importer.spritesheet;
        int renamedCount = 0;
        for (int i = 0; i < sheet.Length; i++)
        {
            if (RenameMap.TryGetValue(sheet[i].name, out var newName))
            {
                sheet[i].name = newName;
                renamedCount++;
            }
        }
        importer.spritesheet = sheet;
#pragma warning restore CS0618

        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();

        return $"Renamed {renamedCount}/{sheet.Length} sprites in {assetPath}";
    }
}
