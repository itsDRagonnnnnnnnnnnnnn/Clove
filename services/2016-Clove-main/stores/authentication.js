import { useEffect, useState } from "react";
import { createContainer } from "unstated-next";
import request from "../lib/request";
import { getCrolve } from "../services/economy";
import { getFriendRequestCount } from "../services/friends";
import { getUnreadMessageCount } from "../services/privateMessages";
import { getInboundTradeCount } from "../services/trades";
import { getMyInfo } from "../services/users";

const AuthenticationStore = createContainer(() => {
  const [userId, setUserId] = useState(null);
  const [username, setUsername] = useState(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [isPending, setIsPending] = useState(true);
  const [Crolve, setCrolve] = useState(null);
  const [tix, setTix] = useState(null);
  const [isStaff, setIsStaff] = useState(null);
  const [notificationCount, setNotificationCount] = useState({
    messages: 0,
    trades: 0,
    friendRequests: 0,
  })

  useEffect(() => {
    getMyInfo().then(result => {
      if (typeof result === 'string') {
        throw new Error('Unexpected Response');
      }
      console.log(result)
      setUserId(result.id);
      setIsStaff(result.isStaff);
      setUsername(result.name);
      setIsAuthenticated(true);
      setIsPending(false);
    }).catch(e => {
      setIsPending(false);
    });
  }, []);

  useEffect(() => {
    if (!userId) return;
    // Get Crolve
    getCrolve({ userId }).then((data) => {
      setCrolve(data.Crolve || 0);
      setTix(data.tickets || 0);
    }).catch(e => {
      // what do we do here?
      console.error('[error] Crolve error', e);
    });
    // Get notifications
    Promise.all([
      getInboundTradeCount(),
      getUnreadMessageCount(),
      getFriendRequestCount(),
    ]).then(([inboundTradeCount, messageCount, friendRequestCount]) => {
      setNotificationCount({
        messages: messageCount,
        friendRequests: friendRequestCount,
        trades: inboundTradeCount,
      })
    })
  }, [userId]);

  return {
    userId,
    username,
    isAuthenticated,
    isPending,

    Crolve,
    tix,

    notificationCount,
    isStaff
  }
});

export default AuthenticationStore;