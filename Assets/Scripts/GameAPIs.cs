using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAPIs
{
    //  public static string baseUrl = "https://cloudtechapps.in/axogamez/api/";//main testing com.allgames.com
    // public static string baseUrl = "https://phpstack-1273952-4603151.cloudwaysapps.com/multigame/api/"; //com.royalpanda.com
    /// <summary>
    /// public static string baseUrl = "https://royalpanda.club/multigame/api/"; //com.royalpanda.com
    /// </summary>
    //  public static string baseUrl = "https://phpstack-1197830-4225584.cloudwaysapps.com/api/"; 
  //  public static string baseUrl = "https://noblegames.in/api/"; //com.noblegames.club
   // public static string baseUrl = "https://kohinoortimer.online/api/"; //com.kohinoortimer.com
   // public static string baseUrl = "https://acerummygame.com/multigame/api/"; //com.acerummygame.com
   // public static string baseUrl = "https://phpstack-1273952-4919558.cloudwaysapps.com/api/"; //com.acerummygame.com
   // public static string baseUrl = "https://gamechanger.otomet.in//api/"; //com.acerummygame.com
   // public static string baseUrl = "https://gamechanger.otomet.in/api/"; //funtargetNew
    public static string baseUrl = "https://funtarget.world/api/"; //funtargetNew funtarget.world/api/Funtarget_v2/take   new https://playkhelojeeto.in/api/
    public static string loginAPi =
        baseUrl+"auth/login"; //param  phone,password 
        
        //"https://malana.fun/axogamez/api/auth/login"; //param  phone,password 
    public static string walatandchipsAPi =
        baseUrl + "wallet"; //param phone
        //"https://malana.fun/axogamez/api/wallet"; //param phone
    public static string timerApi =
        baseUrl + "Dragon_tiger/timer";
        //"https://malana.fun/axogamez/api/Dragon_tiger/timer";
    public static string cardsAPi =
        baseUrl + "documentation/home"; 
        //"https://malana.fun/axogamez/documentation/home"; 
    public static string showGamesAPi =
        baseUrl + "game_settings/games";
        //"https://malana.fun/axogamez/api/game_settings/games";
    public static string withDrawCardsAPi =
        baseUrl + "Dragon_tiger/show_card";
        //"https://malana.fun/axogamez/api/dragon_tiger/show_card";
    public static string placeBettingAPi =
       baseUrl + "dragon_tiger/place_bet";// userid,card name,amount
      //  "https://malana.fun/axogamez/api/dragon_tiger/place_bet";// userid,card name,amount
  
    public static string afterWinAPi =
      baseUrl+"dragon_tiger/update_period";
      //"https://malana.fun/axogamez/api/dragon_tiger/update_period";
      public static string getOtpAPi =
      baseUrl+ "Auth/send_otp"; 
    public static string forGetPasswordAPi =
      baseUrl+ "user/forgot_pass";
    public static string registerUserAPi =
      baseUrl+ "Auth/register"; 
    public static string previousResultsAPi =
      baseUrl+ "Dragon_tiger/results";
    public static string logOutAPi =
      baseUrl+ "user/logout";  
    public static string phonBindingAPi =
      baseUrl+ "Auth/bound_number"; 
    public static string withDrawAPi =
      baseUrl+ "Wallet/withdraw"; 
    public static string showShopChipsAPi =
      baseUrl+ "Game_settings/shop_chips";
    public static string getSpinValuesAPi =
      baseUrl+ "Game_settings/spin_values";
    public static string spinWinAPi =
      baseUrl+ "Wallet/spin_winning";
    public static string paymentMethodsAPi =
      baseUrl+ "Game_settings/payment_gateways";  
    public static string phonePayAPi =
      baseUrl+ "Gateway/testpay";
    public static string manualPayAPi =
      baseUrl+ "Wallet/deposit";
    public static string transectionAPi =
      baseUrl+ "Gateway/check_transaction";
    public static string getQrUpiAPi =
      baseUrl+ "Game_settings/get_qr_upi"; 
    public static string gameSupportAPi =
      baseUrl+ "Game_settings/support_list";
    public static string referAndWinAPi =
      baseUrl+ "Game_settings/lvl_inc_setting";
    public static string dailyBounsAPi =
      baseUrl+ "Daily_bonus";
    public static string bounsClaimAPi =
      baseUrl+ "Daily_bonus/claim_amount"; 
    public static string updateProfileAPi =
      baseUrl+ "user/profile";
    public static string walletToFreezAPi =
      baseUrl+ "Wallet/wallet_to_freeze"; 
    public static string freezToWalletAPi =
      baseUrl+ "Wallet/freeze_to_wallet";
    public static string depositeHistoryAPi =
      baseUrl+ "wallet/deposits";
    public static string widDrawHistoryAPi =
      baseUrl+ "wallet/wid_records";
    public static string otherHistoryAPi =
        baseUrl + "wallet/user_transactions";
    public static string colorGameAPi =
      baseUrl+ "Game_settings/cpg_link"; 
    public static string noticeAndHotAPi =
      baseUrl+ "Game_settings/notices"; 
    public static string firstBounsAPi =
      baseUrl+ "Reffer_earn/my_bonus"; 
    public static string referEarnRefreeAPi =
      baseUrl+ "Reffer_earn/direct_team"; 
    public static string referEarnRankAPi =
      baseUrl+ "Reffer_earn/rank"; 
    public static string bounRecordAllAPi =
      baseUrl+ "Reffer_earn/bonus_records_all";
    public static string sepecificRecordBounsAPi =
      baseUrl+ "Reffer_earn/my_bonus_records";  
    public static string referEarnClaimBounsAPi =
      baseUrl+ "Reffer_earn/claim_bonus"; 
    public static string gameLinkAPi =
      baseUrl+ "Reffer_earn/reffer_text"; 
    public static string playchipAPi =
      baseUrl+ "Game_settings/play_chips"; 
    //tornaments
    public static string turnamentImagesAPi =
      baseUrl+ "tournament"; 
    public static string turnamentRegisterAPi =
      baseUrl+ "tournament/register"; 
    public static string turnamentDetailesAPi =
      baseUrl+ "tournament/details";
    public static string turnamentMyTicketAPi =
      baseUrl+ "tournament/my_tickets";
    public static string turnamentRankDataAPi =
      baseUrl+ "tournament/rank_data"; 
    public static string myturnamentListAPi =
      baseUrl+ "tournament/my_tournaments";  
    public static string myturnamentrewardDataAPi =
      baseUrl+ "tournament/reward_data"; 
    public static string blinkAnimationUserNoteAPi =
      baseUrl+ "Game_settings/user_note";

    //for Manual Payment Bank Details
    public static string bankName;
    public static string bankAcountNumber;
    public static string bankIFSEID;



    [Header("FunTarget Game APis")]
    public static string funTargetTimerApi = baseUrl + "Funtarget_v2/timer";
    public static string funTargetplaceBetApi = baseUrl + "Funtarget_v2/place_bet";
    public static string funTargetFinalresultApi = baseUrl + "Funtarget_v2/show_result";
    public static string funTargetTotalBetApi = baseUrl + "Funtarget/total_bets";
    public static string funTargetWinBetApi = baseUrl + "Funtarget/win_bets";
    public static string funTargetLastTenResultsApi = baseUrl + "Funtarget_v2/results";
    public static string funTargetPeriodIdApi = baseUrl + "Funtarget_v2/period_id";
    public static string funTargetWinBetsApi = baseUrl + "Funtarget_v2/win_bets";
    public static string funTargetTotalBetsCounApi = baseUrl + "Funtarget_v2/total_bets";
    public static string funTargetCancelAllBetsApi = baseUrl + "Funtarget_v2/cancel_all_bets";
    public static string funTargetCancelLastBetsApi = baseUrl + "Funtarget_v2/cancel_last_bet";
    public static string funTargetRechargeRequestApi = baseUrl + "wallet/deposit";
    public static string funTargetMatchSessionApi = baseUrl + "auth/get_session";


    [Header("FunTarget Game Prefes")]
    public static readonly string f_totalBetchip = "f_totalBetchip";
    public static readonly string f_totalWin = "f_totalWin";
    public static readonly string f_totalBetcount = "f_totalBetcount";

    [Header("Aviator Game APis")]
    public static string aviatorBetApi = baseUrl + "Aviator/place_bet";
    public static string aviatorPreResultsApi = baseUrl + "Aviator/results";
    public static string aviatorcrash_atApi = baseUrl + "Aviator/crash_at";
    public static string aviatorUpdateGameApi = baseUrl + "Aviator/update_game";
    public static string aviatorCashOutApi = baseUrl + "Aviator/cash_out";
    public static string aviatorGameStartApi = baseUrl + "Aviator/game_starts_in";

    [Header("Tc Lotrry Game APis")]
    public static string tc_LotryRoundApi = baseUrl + "tc_lottery";
    public static string tc_LotryResultApi = baseUrl + "tc_lottery/results";
    public static string tc_LotryCheckWinLossApi = baseUrl + "tc_lottery/check_winner";
    public static string tc_LotryPlaceBetApi = baseUrl + "tc_lottery/place_bet";
    public static string tc_LotryMyBetsHistoryApi = baseUrl + "tc_lottery/my_bets";

    [Header("Car Roulette Game APis")]
    public static string car_roulette_timerApis = baseUrl + "car_roullete/timer";
    public static string car_roulette_placeBetApis = baseUrl + "car_roullete/place_bet";
    public static string car_roulette_getWinNumberApis = baseUrl + "car_roullete/pre_win_id";
    public static string car_roulette_getResultsApis = baseUrl + "car_roullete/results";



    public static readonly string user_Phone="User_phone";
    public static readonly string user_Password="User_password";
    public static readonly string user_Chips="User_Chips";
    public static readonly string user_WinChips= "User_WinChips";
    public static readonly string user_FreezChips= "User_FreezChips";
    public static readonly string user_bouns= "User_bouns";
    public static readonly string user_id="User_Id";
    public static readonly string user_upid="User_Upid";
    public static readonly string user_name="User_Name";
    public static readonly string login_Done="login_done";
    public static readonly string phoneBinding_Done="phoneBind_done";
    public static readonly string avatar_Id="Avatar_ID";


    #region Funterget Game

    public static void FunTargetSetTotalBet(int chips)
    {
        PlayerPrefs.SetInt(f_totalBetchip, chips);
    } public static void FunTargetSettotalWinBet(int chips)
    {
        PlayerPrefs.SetInt(f_totalWin, chips);
    } public static void FunTargetSettotalBetCoun(int chips)
    {
        PlayerPrefs.SetInt(f_totalBetcount, chips);
    }
    public static int GetFunTargetTotalBet()
    {
        return PlayerPrefs.GetInt(f_totalBetchip);
    } public static int GetFunTargetTotalWinBet()
    {
        return PlayerPrefs.GetInt(f_totalWin);
    }public static int GetFunTargetSettotalBetCoun()
    {
        return PlayerPrefs.GetInt(f_totalBetcount);
    }
    #endregion


    public static string GetUserPassword()
    {
        return PlayerPrefs.GetString(user_Password);
    }
    public static void AddUserChips(float chips)
    {
        PlayerPrefs.SetFloat(user_Chips,chips);
    }   
    public static void AddUserFreezChips(int chips)
    {
        PlayerPrefs.SetInt(user_FreezChips,chips);
    }
    public static int GetUserFreezChips()
    {
        return PlayerPrefs.GetInt(user_FreezChips);
    }
    public static void SetAvatarID(int id)
    {
        PlayerPrefs.SetInt(avatar_Id,id);
    }
    public static int GetAvatarID()
    {
        return PlayerPrefs.GetInt(avatar_Id);
    }
    public static void SetUserUPId(string Upid)
    {
        PlayerPrefs.SetString(user_upid,Upid);
    }
    public static string GetUserUPID()
    {
        return PlayerPrefs.GetString(user_upid);
    }
    public static void SetUserName(string user)
    {
        PlayerPrefs.SetString(user_name,user);
    }
    public static string GetUserName()
    {
        return PlayerPrefs.GetString(user_name);
    }
    public static void AddUserWinningChips(int chips)
    {
        PlayerPrefs.SetInt(user_WinChips, chips);
    }  
    public static void AddUserbouns(int chips)
    {
        PlayerPrefs.SetInt(user_bouns, chips);
    }
    public static int GetUserBouns()
    {
        return PlayerPrefs.GetInt(user_bouns);
    }
    public static float GetUserChips()
    {
      return  PlayerPrefs.GetFloat(user_Chips);
    }  
    public static int GetUserID()
    {
      return  PlayerPrefs.GetInt(user_id);
    }  
    
    public static int GetUserWinChips()
    {
      return  PlayerPrefs.GetInt(user_WinChips);
    }
    public static string GetUserPhone()
    {
       return PlayerPrefs.GetString(user_Phone);
    }
}
