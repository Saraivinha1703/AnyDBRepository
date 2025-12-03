#!/usr/bin/env bash

echo "Trying to connect to mongo1..."

until mongosh --host mongo1:2717 --eval "printjson(db.serverStatus())"
do
	sleep 1
	COUNTER=$((COUNTER+1))
	if [ $COUNTER = 30 ]; then
		echo "Mongo database didn't initialize within 30 seconds, exiting..."
		exit 1
	fi
done

mongosh --host mongo1:2717 --eval "rs.initiate({_id: 'rs0', members: [{ _id: 0, host: 'mongo1:2717' }, { _id: 1, host: 'mongo2:2727' }]})"
exit 0
